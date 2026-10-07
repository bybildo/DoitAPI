using Application.DTOs.Collection.Response;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Infrastructure.Persistence.Repositories
{
    public class CollectionRepository : ICollectionRepository
    {
        private readonly AppDbContext _dbContext;

        public CollectionRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Guid> CreateAsync(Collection collection, CancellationToken cancellationToken)
        {
            await _dbContext.Collections.AddAsync(collection, cancellationToken);
            return collection.PublicId;
        }

        public async Task DeleteAsync(Collection collection, CancellationToken cancellationToken)
        {
            _dbContext.Collections.Remove(collection);
        }

        public async Task<Collection> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections.FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
        }

        public async Task<Collection> GetByPublicIdWithAllAccessAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections.Include(c => c.UserCollectionAccess).FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
        }

        public async Task<Collection> GetByPublicIdWithChildAndUserAccessAsync(long userId, Guid publicIds, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                .Include(c => c.UserCollectionAccess.Where(ca => ca.UserId == userId))
                .Include(c => c.ChildCollections)
                .Include(c => c.CollectionLessons)
                .Where(c => c.PublicId == publicIds)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<Collection>> GetByPublicIdsWithChildAndUserAccessAsync(long userId, List<Guid> publicIds, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                .Include(c => c.UserCollectionAccess.Where(ca => ca.UserId == userId))
                .Include(c => c.ChildCollections)
                .Include(c => c.CollectionLessons)
                .Where(c => publicIds.Contains(c.PublicId))
                .ToListAsync(cancellationToken);
        }

        public async Task<Collection?> GetByPublicIdWithDetailsAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                 .AsSplitQuery()
                 .Include(c => c.ParentCollection)
                 .Include(c => c.UserCollectionAccess)
                 .Include(c => c.ChildCollections)
                     .ThenInclude(child => child.UserCollectionAccess)
                 .FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
        }

        public async Task<Collection?> GetByPublicIdWithItemsAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                .AsSplitQuery()
                .Include(c => c.UserCollectionAccess)
                .Include(c => c.ChildCollections)
                .Include(c => c.CollectionLessons)
                    .ThenInclude(cl => cl.Lesson)
                .FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
        }

        public async Task<CollectionRawData?> GetCollectionRawDataAsync(Guid collectionId, CancellationToken ct)
        {
            return await _dbContext.Collections
                .AsNoTracking()
                .Where(c => c.PublicId == collectionId)
                .Select(c => new CollectionRawData
                {
                    PublicId = c.PublicId,
                    Title = c.Title,
                    Description = c.Description,
                    ParentPublicId = c.ParentCollection != null ? (Guid?)c.ParentCollection.PublicId : null,
                    CollectionCount = c.ChildCollections.Count,
                    LessonCount = c.CollectionLessons.Count,
                    PrivacyType = c.PrivacyType,
                    UserId = c.UserId,
                    AllowedUserIds = c.UserCollectionAccess.Select(uca => uca.UserId).ToList(),

                    DirectLessonPublicIds = c.CollectionLessons
                        .Select(cl => cl.Lesson.PublicId)
                        .ToList(),

                    ChildCollections = c.ChildCollections.Select(child => new ChildCollectionRawData
                    {
                        PublicId = child.PublicId,
                        Title = child.Title,
                        CollectionCount = child.ChildCollections.Count,
                        LessonCount = child.CollectionLessons.Count,
                        ChildLessonPublicIds = child.CollectionLessons
                            .Select(cl => cl.Lesson.PublicId)
                            .ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync(ct);
        }
    }
}
