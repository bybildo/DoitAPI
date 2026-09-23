using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICollectionRepository
    {
        Task<Guid> CreateAsync(Collection collection, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdWithDetailsAsync(Guid publicId, CancellationToken cancellationToken);
        Task<List<Collection>> GetByPublicIdsWithChildAsync(List<Guid> publicId, CancellationToken cancellationToken);
    }
}
