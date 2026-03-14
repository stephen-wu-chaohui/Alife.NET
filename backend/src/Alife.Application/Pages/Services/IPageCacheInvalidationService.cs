namespace Alife.Application.Pages.Services;

public interface IPageCacheInvalidationService
{
    void RemoveGlobal(string lang);
    void RemoveBySlug(string slug, string lang);
    void RemoveGroupPages(Guid groupId, string lang);
}
