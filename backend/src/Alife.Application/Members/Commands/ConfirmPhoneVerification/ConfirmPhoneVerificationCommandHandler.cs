using Alife.Application.Abstractions.Integrations;
using Alife.Application.Common.Interfaces;
using Alife.Application.Common.Models;
using Alife.Application.Members.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Alife.Application.Members.Commands.ConfirmPhoneVerification;

public sealed class ConfirmPhoneVerificationCommandHandler(
    IAlifeDbContext dbContext,
    ITwilioVerifyService twilioVerifyService)
    : IRequestHandler<ConfirmPhoneVerificationCommand, AppResult<MemberActionResultDto>>
{
    public async Task<AppResult<MemberActionResultDto>> Handle(
        ConfirmPhoneVerificationCommand request,
        CancellationToken cancellationToken)
    {
        var verified = await twilioVerifyService.ConfirmCodeAsync(request.PhoneE164, request.Code, cancellationToken);
        if (!verified)
        {
            return AppResult<MemberActionResultDto>.Validation("Invalid code.");
        }

        var alreadyRegistered = await dbContext.Members.AnyAsync(
            x => x.Id != request.CurrentMemberId && x.IsRegistered && x.PhoneE164 == request.PhoneE164,
            cancellationToken);

        if (alreadyRegistered)
        {
            return AppResult<MemberActionResultDto>.Conflict("Phone already registered.");
        }

        var member = await dbContext.Members.FirstOrDefaultAsync(x => x.Id == request.CurrentMemberId, cancellationToken);
        if (member is null)
        {
            return AppResult<MemberActionResultDto>.NotFound("Current member was not found.");
        }

        member.PhoneE164 = request.PhoneE164;
        member.PhoneVerifiedUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        return AppResult<MemberActionResultDto>.Success(new MemberActionResultDto(true));
    }
}
