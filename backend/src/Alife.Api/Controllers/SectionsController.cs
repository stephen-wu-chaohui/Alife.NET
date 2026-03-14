using Alife.Api.Results;
using Alife.Application.Abstractions.Identity;
using Alife.Application.Sections.Commands.ReplaceSectionLinks;
using Alife.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Alife.Api.Controllers;

[ApiController]
[Route("api/sections")]
[Authorize]
public class SectionsController(IMediator mediator, ICurrentMemberAccessor currentMemberAccessor) : ControllerBase
{
    [HttpPut("{id:guid}/links")]
    public async Task<IActionResult> ReplaceLinks(Guid id, [FromBody] ReplaceLinksRequest request, CancellationToken cancellationToken)
    {
        var currentMemberId = currentMemberAccessor.GetCurrentMemberId();
        if (currentMemberId is null)
        {
            return Unauthorized();
        }

        var result = await mediator.Send(
            new ReplaceSectionLinksCommand(
                id,
                currentMemberId.Value,
                request.Links.Select(x => new ReplaceSectionLinkItem(
                    x.Type,
                    x.TargetGroupId,
                    x.TargetPageId,
                    x.Title,
                    x.ImageUrl,
                    x.SortOrder)).ToList()),
            cancellationToken);

        return this.ToActionResult(result);
    }

    public record ReplaceLinksRequest(List<LinkItemRequest> Links);
    public record LinkItemRequest(LinkType Type, Guid? TargetGroupId, Guid? TargetPageId, string Title, string? ImageUrl, int SortOrder);
}
