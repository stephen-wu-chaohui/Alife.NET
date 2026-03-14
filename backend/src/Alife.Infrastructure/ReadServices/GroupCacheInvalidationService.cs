using Alife.Application.Groups.Services;
using Microsoft.Extensions.Caching.Memory;

namespace Alife.Infrastructure.ReadServices;

public sealed class GroupCacheInvalidationService(IMemoryCache memoryCache) : IGroupCacheInvalidationService
{
    public void RemoveGroup(Guid groupId) => memoryCache.Remove(GroupCacheKeys.ById(groupId));
    public void RemoveChurch() => memoryCache.Remove(GroupCacheKeys.Church());
    public void RemoveSubgroups(Guid groupId) => memoryCache.Remove(GroupCacheKeys.Subgroups(groupId));
    public void RemoveMemberships(Guid groupId) => memoryCache.Remove(GroupCacheKeys.Memberships(groupId));
}
