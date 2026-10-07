using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IUserCollectionAccessRepository
    {
        Task<List<long>> GetExistingIdsAsync(long collectionId, CancellationToken ct);
        Task AddAsync(List<UserCollectionAccess> userCollectionAccesses, CancellationToken ct);
        Task DeleteAsync(List<UserCollectionAccess> userCollectionAccesses, CancellationToken ct);
    }
}