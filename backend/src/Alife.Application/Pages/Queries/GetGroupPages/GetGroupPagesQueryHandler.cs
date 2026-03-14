using Alife.Application.Common.Models;
using Alife.Application.Groups.Services;
using Alife.Application.Pages.Dtos;
using Alife.Application.Pages.Services;
using Alife.Domain.Enums;
using MediatR;

namespace Alife.Application.Pages.Queries.GetGroupPages;

public sealed class GetGroupPagesQueryHandler(
    IPageReadService pageReadService,
    IGroupAuthorizationService groupAuthorizationService)
    : IRequestHandler<GetGroupPagesQuery, AppResult<IReadOnlyList<PageDto>>>
{
    public async Task<AppResult<IReadOnlyList<PageDto>>> Handle(GetGroupPagesQuery request, CancellationToken cancellationToken)
    {
        var isLeaderOrCoLeader = await groupAuthorizationService.IsLeaderOrCoLeaderAsync(
            request.GroupId,
            request.CurrentMemberId,
            cancellationToken);

        var isApproved = await groupAuthorizationService.IsApprovedMemberAsync(
            request.GroupId,
            request.CurrentMemberId,
            cancellationToken);

        if (!isApproved && !isLeaderOrCoLeader)
        {
            return AppResult<IReadOnlyList<PageDto>>.Forbidden("You do not have access to this group's pages.");
        }

        var pages = await pageReadService.GetGroupPagesAsync(request.GroupId, request.Language, cancellationToken);
        if (!isLeaderOrCoLeader)
        {
            pages = pages
                .Where(x => x.Visibility != PageVisibility.InvisibleDraft || x.CreatedByMemberId == request.CurrentMemberId)
                .ToList();
        }

        return AppResult<IReadOnlyList<PageDto>>.Success(pages);
    }
}
