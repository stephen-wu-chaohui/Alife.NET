using Alife.Application.Abstractions.Integrations;

namespace Alife.Infrastructure.Integrations;

public class StubTwilioVerifyService : ITwilioVerifyService
{
	public Task<bool> StartVerificationAsync(string phoneE164, CancellationToken cancellationToken = default)
		=> Task.FromResult(true);

	public Task<bool> ConfirmCodeAsync(string phoneE164, string code, CancellationToken cancellationToken = default)
		=> Task.FromResult(code == "000000");
}