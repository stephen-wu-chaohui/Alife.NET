namespace Alife.Application.Abstractions.Integrations;

public interface ITwilioVerifyService
{
	Task<bool> StartVerificationAsync(string phoneE164, CancellationToken cancellationToken = default);
	Task<bool> ConfirmCodeAsync(string phoneE164, string code, CancellationToken cancellationToken = default);
}