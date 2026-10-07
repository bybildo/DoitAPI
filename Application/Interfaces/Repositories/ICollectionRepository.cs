using Application.DTOs.Collection.Response;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICollectionRepository
    {
        Task<Guid> CreateAsync(Collection collection, CancellationToken cancellationToken);
        Task DeleteAsync(Collection collection, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdWithAllAccessAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdWithDetailsAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection?> GetByPublicIdWithItemsAsync(Guid publicId, CancellationToken cancellationToken);
        Task<List<Collection>> GetByPublicIdsWithChildAndUserAccessAsync(long userId, List<Guid> publicIds, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdWithChildAndUserAccessAsync(long userId, Guid publicIds, CancellationToken cancellationToken);
        Task<CollectionRawData?> GetCollectionRawDataAsync(Guid collectionId, CancellationToken ct);
    }
}
