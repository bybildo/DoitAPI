using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class CollectionRepository : ICollectionRepository
    {
        private readonly AppDbContext _dbContext;

        public async Task<Guid> CreateAsync(Collection collection, CancellationToken cancellationToken)
        {
            await _dbContext.Collections.AddAsync(collection, cancellationToken);
            return collection.PublicId;
        }

        public async Task<Collection> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections.FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
        }

        public async Task<List<Collection>> GetByPublicIdsWithChildAsync(List<Guid> publicIds, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                .Include(c => c.ChildCollections)
                .Include(c => c.CollectionLessons)
                .Where(c => publicIds.Contains(c.PublicId))
                .ToListAsync(cancellationToken);
        }

        public async Task<Collection> GetByPublicIdWithDetailsAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                .AsSplitQuery()
                .Include(c => c.ParentCollection)

                .Include(c => c.CollectionLessons)
                    .ThenInclude(cl => cl.Lesson)

                .Include(c => c.ChildCollections)
                    .ThenInclude(child => child.CollectionLessons)
                        .ThenInclude(cl => cl.Lesson)

                .Include(c => c.ChildCollections)
                    .ThenInclude(child => child.ChildCollections)

                .FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
        }
    }
}
