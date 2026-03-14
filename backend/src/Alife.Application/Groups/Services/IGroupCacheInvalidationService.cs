namespace Alife.Application.Groups.Services;

public interface IGroupCacheInvalidationService
{
    void RemoveGroup(Guid groupId);
    void RemoveChurch();
    void RemoveSubgroups(Guid groupId);
    void RemoveMemberships(Guid groupId);
}
