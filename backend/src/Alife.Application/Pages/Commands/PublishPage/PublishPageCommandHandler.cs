using Alife.Application.Common.Interfaces;
using Alife.Application.Common.Models;
using Alife.Application.Groups.Services;
using Alife.Application.Pages.Dtos;
using Alife.Application.Pages.Services;
using Alife.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Alife.Application.Pages.Commands.PublishPage;

public sealed class PublishPageCommandHandler(
    IAlifeDbContext dbContext,
    IGroupAuthorizationService groupAuthorizationService,
    IPageCacheInvalidationService pageCacheInvalidationService)
    : IRequestHandler<PublishPageCommand, AppResult<PageActionResultDto>>
{
    public async Task<AppResult<PageActionResultDto>> Handle(PublishPageCommand request, CancellationToken cancellationToken)
    {
        var page = await dbContext.Pages.FirstOrDefaultAsync(x => x.Id == request.PageId, cancellationToken);
        if (page is null)
        {
            return AppResult<PageActionResultDto>.NotFound("Page was not found.");
        }

        if (page.Scope == PageScope.Global)
        {
            if (!await groupAuthorizationService.IsAdminAsync(request.CurrentMemberId, cancellationToken))
            {
                return AppResult<PageActionResultDto>.Forbidden("You do not have permission to publish this page.");
            }
        }
        else if (page.OwnerGroupId is null ||
                 !await groupAuthorizationService.IsLeaderOrCoLeaderAsync(
                     page.OwnerGroupId.Value,
                     request.CurrentMemberId,
                     cancellationToken))
        {
            return AppResult<PageActionResultDto>.Forbidden("You do not have permission to publish this page.");
        }

        page.Visibility = request.Visibility;
        page.UpdatedUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        InvalidatePage(page);

        return AppResult<PageActionResultDto>.Success(new PageActionResultDto(true));
    }

    private void InvalidatePage(Domain.Entities.Page page)
    {
        pageCacheInvalidationService.RemoveBySlug(page.Slug, page.Language);

        if (page.Scope == PageScope.Global)
        {
            pageCacheInvalidationService.RemoveGlobal(page.Language);
            return;
        }

        if (page.OwnerGroupId.HasValue)
        {
            pageCacheInvalidationService.RemoveGroupPages(page.OwnerGroupId.Value, page.Language);
        }
    }
}
