using Alife.Api.Results;
using Alife.Api.Security;
using Alife.Application.Abstractions.Identity;
using Alife.Application.Members.Commands.ConfirmPhoneVerification;
using Alife.Application.Members.Commands.RegisterMember;
using Alife.Application.Members.Commands.StartPhoneVerification;
using Alife.Application.Members.Queries.GetCurrentMemberProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Alife.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class MembersController(
    IMediator mediator,
    ICurrentMemberAccessor currentMemberAccessor,
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var currentMemberId = currentMemberAccessor.GetCurrentMemberId();
        if (currentMemberId is null)
        {
            return Unauthorized();
        }

        var result = await mediator.Send(new GetCurrentMemberProfileQuery(currentMemberId.Value), cancellationToken);
        return result.Status == Application.Common.Models.AppResultStatus.NotFound
            ? Unauthorized()
            : this.ToActionResult(result);
    }

    [HttpPost("members/phone/start")]
    public async Task<IActionResult> StartPhoneVerification([FromBody] StartPhoneRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StartPhoneVerificationCommand(request.PhoneE164), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("members/phone/confirm")]
    public async Task<IActionResult> ConfirmPhoneVerification([FromBody] ConfirmPhoneRequest request, CancellationToken cancellationToken)
    {
        var currentMemberId = currentMemberAccessor.GetCurrentMemberId();
        if (currentMemberId is null)
        {
            return Unauthorized();
        }

        var result = await mediator.Send(
            new ConfirmPhoneVerificationCommand(currentMemberId.Value, request.PhoneE164, request.Code),
            cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("members/register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var currentMemberId = currentMemberAccessor.GetCurrentMemberId();
        if (currentMemberId is null)
        {
            return Unauthorized();
        }

        var result = await mediator.Send(
            new RegisterMemberCommand(currentMemberId.Value, request.Name, request.Sex, request.Age, request.Email),
            cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            return this.ToActionResult(result);
        }

        AuthCookie.WriteCookie(Response, result.Value.Token, result.Value.ExpiresUtc, environment.IsDevelopment());
        return Ok(new { ok = true, expiresUtc = result.Value.ExpiresUtc });
    }

    public record StartPhoneRequest(string PhoneE164);
    public record ConfirmPhoneRequest(string PhoneE164, string Code);
    public record RegisterRequest(string Name, string? Sex, int? Age, string? Email);
}
