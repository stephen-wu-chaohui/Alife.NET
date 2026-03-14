using Alife.Application.Abstractions.Integrations;
using Alife.Application.Common.Models;
using Alife.Application.Members.Dtos;
using MediatR;

namespace Alife.Application.Members.Commands.StartPhoneVerification;

public sealed class StartPhoneVerificationCommandHandler(ITwilioVerifyService twilioVerifyService)
    : IRequestHandler<StartPhoneVerificationCommand, AppResult<MemberActionResultDto>>
{
    public async Task<AppResult<MemberActionResultDto>> Handle(
        StartPhoneVerificationCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.PhoneE164))
        {
            return AppResult<MemberActionResultDto>.Validation("phoneE164 is required.");
        }

        var ok = await twilioVerifyService.StartVerificationAsync(request.PhoneE164, cancellationToken);
        return ok
            ? AppResult<MemberActionResultDto>.Success(new MemberActionResultDto(true))
            : AppResult<MemberActionResultDto>.Validation("Unable to start verification.");
    }
}
