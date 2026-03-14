using Alife.Application.Pages.Services;
using Microsoft.Extensions.Caching.Memory;

namespace Alife.Infrastructure.ReadServices;

public sealed class PageCacheInvalidationService(IMemoryCache memoryCache) : IPageCacheInvalidationService
{
    public void RemoveGlobal(string lang) => memoryCache.Remove(PageCacheKeys.Global(lang));
    public void RemoveBySlug(string slug, string lang) => memoryCache.Remove(PageCacheKeys.BySlug(slug, lang));
    public void RemoveGroupPages(Guid groupId, string lang) => memoryCache.Remove(PageCacheKeys.GroupPages(groupId, lang));
}
