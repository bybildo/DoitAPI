using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface ICollectionPrivacyService
    {
        bool HasAccess(long userId, Collection collection);
        Task<List<long>> GetExistingAccessUserIdsAsync(long lessonId, CancellationToken ct);
        Task AddUsersAccessAsync(List<UserCollectionAccess> userCollectionAccesses, CancellationToken ct, bool saveChanges = true);
        Task DeleteUserAccessAsync(List<UserCollectionAccess> userCollectionAccess, CancellationToken ct, bool saveChanges = true);
    }
}
