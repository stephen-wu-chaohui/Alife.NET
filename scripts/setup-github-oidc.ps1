#Requires -Version 5.1

<#
  Sets up Azure Federated Identity (OIDC) for a GitHub Actions workflow.
  Prerequisite: Azure CLI (`az`) installed and available in PATH.
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

# ==========================
# Editable Input Variables
# ==========================
$AppName = "Alife-GitHub-OIDC"
$GitHubOrg = "stephen-wu-chaohui"
$GitHubRepo = "Alife"
$Branch = "main"
$ResourceGroup = "ccalc"
$SubscriptionId = "f909751a-dc61-4aa8-8a06-2e9e932fc02d"

function Assert-LastExitCode {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Action
    )

    if ($LASTEXITCODE -ne 0) {
        throw "Failed to $Action (az exit code: $LASTEXITCODE)."
    }
}

if (-not (Get-Command az -ErrorAction SilentlyContinue)) {
    throw "Azure CLI ('az') is not installed or not in PATH."
}

Write-Host "Checking Azure CLI login status..."
az account show --output none 1>$null 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-Host "No active Azure CLI session found. Opening login..."
    az login --output none
    Assert-LastExitCode "log in to Azure CLI"
}

Write-Host "Setting active subscription to $SubscriptionId..."
az account set --subscription $SubscriptionId --output none
Assert-LastExitCode "set Azure subscription"

$TenantId = az account show --query tenantId -o tsv
Assert-LastExitCode "read Azure tenant ID"

Write-Host "Creating Azure AD application '$AppName'..."
$appJson = az ad app create `
    --display-name $AppName `
    --sign-in-audience AzureADMyOrg `
    --query "{appId:appId,id:id}" `
    -o json
Assert-LastExitCode "create Azure AD application"

$app = $appJson | ConvertFrom-Json
$ClientId = $app.appId
$AppObjectId = $app.id

if ([string]::IsNullOrWhiteSpace($ClientId) -or [string]::IsNullOrWhiteSpace($AppObjectId)) {
    throw "Application creation succeeded but required IDs were not returned."
}

Write-Host "Creating service principal for app ID $ClientId..."
az ad sp create --id $ClientId --output none
Assert-LastExitCode "create service principal"

Write-Host "Resolving service principal object ID..."
Start-Sleep -Seconds 8
$SpObjectId = az ad sp show --id $ClientId --query id -o tsv
Assert-LastExitCode "read service principal object ID"

if ([string]::IsNullOrWhiteSpace($SpObjectId)) {
    throw "Service principal object ID is empty."
}

$Subject = "repo:$GitHubOrg/$GitHubRepo:ref:refs/heads/$Branch"
$CredentialName = ("github-{0}-{1}-{2}" -f $GitHubOrg, $GitHubRepo, $Branch).ToLower()
$CredentialName = $CredentialName -replace "[^a-z0-9-]", "-"
$CredentialName = $CredentialName.Trim("-")
if ($CredentialName.Length -gt 120) {
    $CredentialName = $CredentialName.Substring(0, 120)
}

$federatedCredential = @{
    name      = $CredentialName
    issuer    = "https://token.actions.githubusercontent.com"
    subject   = $Subject
    audiences = @("api://AzureADTokenExchange")
}

$tempFile = Join-Path $env:TEMP ("federated-credential-{0}.json" -f [Guid]::NewGuid().ToString("N"))
$federatedCredential | ConvertTo-Json -Depth 5 | Set-Content -Path $tempFile -Encoding UTF8

try {
    Write-Host "Creating federated credential for GitHub Actions..."
    az ad app federated-credential create --id $AppObjectId --parameters "@$tempFile" --output none
    Assert-LastExitCode "create federated credential"
}
finally {
    if (Test-Path -LiteralPath $tempFile) {
        Remove-Item -LiteralPath $tempFile -Force
    }
}

Write-Host "Resolving resource group scope..."
$ResourceGroupId = az group show --name $ResourceGroup --subscription $SubscriptionId --query id -o tsv
Assert-LastExitCode "read resource group scope"

if ([string]::IsNullOrWhiteSpace($ResourceGroupId)) {
    throw "Could not resolve resource group '$ResourceGroup'."
}

Write-Host "Assigning Contributor role on resource group '$ResourceGroup'..."
az role assignment create `
    --assignee-object-id $SpObjectId `
    --assignee-principal-type ServicePrincipal `
    --role "Contributor" `
    --scope $ResourceGroupId `
    --output none
Assert-LastExitCode "assign Contributor role"

# SQL Firewall note:
# GitHub-hosted runners use dynamic outbound IPs. You must allow the runner IP in Azure SQL firewall
# before migration jobs can connect. Template command:
# az sql server firewall-rule create --resource-group <rg> --server <sql-server-name> `
#   --name AllowGitHubRunner --start-ip-address <runner-ip> --end-ip-address <runner-ip>

Clear-Host
Write-Host "========================================="
Write-Host "GitHub Secrets to configure"
Write-Host "========================================="
Write-Host "AZURE_CLIENT_ID=$ClientId"
Write-Host "AZURE_TENANT_ID=$TenantId"
Write-Host "AZURE_SUBSCRIPTION_ID=$SubscriptionId"
Write-Host "========================================="
