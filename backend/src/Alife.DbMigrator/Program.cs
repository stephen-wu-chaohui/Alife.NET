using Alife.Infrastructure;
using Alife.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// Explicitly set the base path for configuration
var configPath = AppContext.BaseDirectory;
builder.Configuration
    .SetBasePath(configPath)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: false);

builder.Services.AddInfrastructure(builder.Configuration);

using var host = builder.Build();
using var scope = host.Services.CreateScope();

var dbContext = scope.ServiceProvider.GetRequiredService<AlifeDbContext>();
await dbContext.Database.MigrateAsync();
var seedSummary = await SeedData.EnsureSeededAsync(dbContext);

Console.WriteLine(
    $"Seed summary: baselineSeeded={seedSummary.BaselineSeeded}; " +
    $"targetPhone={seedSummary.TargetPhoneE164}; " +
    $"memberFound={seedSummary.TargetMemberFound}; " +
    $"pagesFound={seedSummary.TargetMemberPagesFound}; " +
    $"sectionsInserted={seedSummary.SectionsInserted}");

Console.WriteLine("Migration and seed completed.");
