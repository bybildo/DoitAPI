using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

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

        public async Task<Collection?> GetByPublicIdWithDetailsAndItemsAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                .AsSplitQuery()
                .Include(c => c.UserCollectionAccess)
                .Include(c => c.CollectionLessons)
                .Include(c => c.ChildCollections)
                    .ThenInclude(child => child.CollectionLessons)
                .FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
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

        public async Task<Collection?> GetFullTreeByPublicIdAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                .AsSplitQuery()
                .Include(c => c.CollectionLessons)
                .Include(c => c.ChildCollections)
                    .ThenInclude(child => child.CollectionLessons)
                .FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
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

        public async Task<Collection?> GetByPublicIdWithUserSettingsAsync(Guid publicId, long userId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                .Include(c => c.UserCollectionSettings.Where(s => s.UserId == userId))
                .FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
        }

        public async Task AddUserCollectionSettingsAsync(UserCollectionSettings settings, CancellationToken cancellationToken)
        {
            await _dbContext.UserCollectionSettings.AddAsync(settings, cancellationToken);
        }

        public async Task<CollectionRawData?> GetCollectionRawDataAsync(Guid collectionId, long userId, CancellationToken ct)
        {
            return await _dbContext.Collections
                .AsNoTracking()
                .Where(c => c.PublicId == collectionId)
                .Select(c => new CollectionRawData
                {
                    Id = c.Id,
                    PublicId = c.PublicId,
                    Title = c.Title,
                    Description = c.Description,
                    ParentPublicId = c.ParentCollection != null ? (Guid?)c.ParentCollection.PublicId : null,
                    CollectionCount = c.ChildCollections.Count,
                    LessonCount = c.CollectionLessons.Count,
                    PrivacyType = c.PrivacyType,
                    UserId = c.UserId,
                    AllowedUserIds = c.UserCollectionAccess.Select(uca => uca.UserId).ToList(),
                    TitleGuidResponse = c.CopyFrom != null && c.CopyFrom.PrivacyType == PrivacyType.Public ? new TitleGuidResponse() { Guid = c.CopyFrom.PublicId, Title = c.CopyFrom.Title } : null,

                    AuthorId = c.User.PublicId,
                    AuthorName = c.User.Username ?? string.Empty,
                    AuthorUrl = c.User.PictureUrl ?? string.Empty,
                    IsAuthor = c.UserId == userId,

                    UpdatedAt = c.UpdatedAt,
                    IsFavorite = c.UserCollectionSettings.Any(s => s.UserId == userId && s.IsFavorite),
                    LastOpenedAt = c.UserCollectionSettings
                        .Where(s => s.UserId == userId)
                        .Select(s => (DateTime?)s.OpenedAt)
                        .FirstOrDefault(),

                    DirectLessonPublicIds = c.CollectionLessons
                        .Select(cl => cl.Lesson.PublicId)
                        .ToList(),

                    ChildCollections = c.ChildCollections.Select(child => new ChildCollectionRawData
                    {
                        PublicId = child.PublicId,
                        Title = child.Title,
                        CollectionCount = child.ChildCollections.Count,
                        LessonCount = child.CollectionLessons.Count,
                        ImageUrl = child.ImageUrl,
                        OpenedAt = child.UserCollectionSettings
                            .Where(s => s.UserId == userId)
                            .Select(s => (DateTime?)s.OpenedAt)
                            .FirstOrDefault(),
                        ChildLessonPublicIds = child.CollectionLessons
                            .Select(cl => cl.Lesson.PublicId)
                            .ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync(ct);
        }

        public async Task TouchOpenTimeAsync(long userId, long collectionId, CancellationToken ct)
        {
            var settings = await _dbContext.UserCollectionSettings
                .FirstOrDefaultAsync(s => s.UserId == userId && s.CollectionId == collectionId, ct);

            if (settings == null)
            {
                await _dbContext.UserCollectionSettings.AddAsync(new UserCollectionSettings(userId, collectionId)
                {
                    OpenedAt = DateTime.UtcNow
                }, ct);
            }
            else
                settings.OpenedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<List<ShortCollectionRawData>> GetMyCollectionsRawAsync(long userId, PaginationRequest req, CancellationToken ct)
        {
            return await _dbContext.Collections
                .AsNoTracking()
                .Where(c => c.UserId == userId && c.ParentCollectionId == null && c.Level == 0)
                .OrderByDescending(c => c.Id)
                .Skip(req.Skip)
                .Take(req.Take)
                .Select(c => new ShortCollectionRawData
                {
                    Id = c.PublicId,
                    Title = c.Title,
                    LessonCount = c.CollectionLessons.Count,
                    CollectionCount = c.ChildCollections.Count,
                    UpdatedAt = c.UpdatedAt,
                    ImageUrl = c.ImageUrl,
                    OpenedAt = c.UserCollectionSettings.Where(s => s.UserId == userId).Select(s => (DateTime?)s.OpenedAt).FirstOrDefault()
                })
                .ToListAsync(ct);
        }

        public async Task<List<ShortCollectionRawData>> GetLastOpenCollectionsRawAsync(long userId, PaginationRequest req, CancellationToken ct)
        {
            return await _dbContext.Collections
                .AsNoTracking()
                .Where(c => c.UserCollectionSettings.Any(s => s.UserId == userId && s.OpenedAt != null))
                .OrderByDescending(c => c.UserCollectionSettings.Where(s => s.UserId == userId).Max(s => s.OpenedAt))
                .Skip(req.Skip)
                .Take(req.Take)
                .Select(c => new ShortCollectionRawData
                {
                    Id = c.PublicId,
                    Title = c.Title,
                    LessonCount = c.CollectionLessons.Count,
                    CollectionCount = c.ChildCollections.Count,
                    UpdatedAt = c.UpdatedAt,
                    ImageUrl = c.ImageUrl,
                    OpenedAt = c.UserCollectionSettings.Where(s => s.UserId == userId).Select(s => (DateTime?)s.OpenedAt).FirstOrDefault()
                })
                .ToListAsync(ct);
        }

        public async Task<List<ShortCollectionRawData>> GetUserCollectionsRawAsync(long userId, Guid fromUserId, SearchRequest req, CancellationToken ct)
        {
            var query = _dbContext.Collections.AsNoTracking()
                .Where(c => c.User.PublicId == fromUserId && c.ParentCollectionId == null && c.Level == 0)
                .Where(c => c.PrivacyType == PrivacyType.Public || c.UserId == userId || c.UserCollectionAccess.Any(a => a.UserId == userId));

            if (!string.IsNullOrWhiteSpace(req.Text))
            {
                var searchText = req.Text.Trim();
                query = query.Where(x => EF.Functions.ILike(x.Title, $"%{searchText}%"));
            }

            return await query
                .OrderByDescending(c => c.Id)
                .Skip(req.Skip)
                .Take(req.Take)
                .Select(c => new ShortCollectionRawData
                {
                    Id = c.PublicId,
                    Title = c.Title,
                    LessonCount = c.CollectionLessons.Count,
                    CollectionCount = c.ChildCollections.Count,
                    UpdatedAt = c.UpdatedAt,
                    ImageUrl = c.ImageUrl,
                    OpenedAt = c.UserCollectionSettings.Where(s => s.UserId == userId).Select(s => (DateTime?)s.OpenedAt).FirstOrDefault()
                })
                .ToListAsync(ct);
        }

        public async Task<List<ShortCollectionRawData>> GetCollectionBySearchRequestRawAsync(long userId, SearchRequest req, CancellationToken ct)
        {
            var query = _dbContext.Collections.AsNoTracking()
                .Where(c => c.PrivacyType == PrivacyType.Public
                         || c.UserId == userId
                         || c.UserCollectionAccess.Any(a => a.UserId == userId));

            if (req.InteractedOnly)
            {
                query = query.Where(x => x.UserCollectionSettings.Any(s => s.UserId == userId));
            }

            return await ExecuteSearchPipelineAsync(query, userId, req, ct);
        }

        public async Task<List<ShortCollectionRawData>> GetMyCollectionBySearchRequestRawAsync(long userId, SearchWithLessonOrCollectionRequest req, CancellationToken ct)
        {
            var query = _dbContext.Collections.AsNoTracking()
                .Where(c => c.UserId == userId);

            if (req.InteractedOnly)
            {
                query = query.Where(x => x.UserCollectionSettings.Any(s => s.UserId == userId));
            }

            return await ExecuteSearchPipelineAsync(query, userId, req, ct, req.LessonOrCollectionId);
        }

        public async Task<List<ShortCollectionRawData>> GetMyCollectionByOpenAndSearchRequestRawAsync(long userId, SearchRequest req, CancellationToken ct)
        {
            var query = _dbContext.Collections.AsNoTracking()
                .Where(c => c.UserCollectionSettings.Any(s => s.UserId == userId))
                .Where(c => c.PrivacyType == PrivacyType.Public
                         || c.UserId == userId
                         || c.UserCollectionAccess.Any(a => a.UserId == userId));

            return await ExecuteSearchPipelineAsync(query, userId, req, ct);
        }

        private async Task<List<ShortCollectionRawData>> ExecuteSearchPipelineAsync(IQueryable<Collection> query, long userId, SearchRequest req, CancellationToken ct, Guid? lessonOrCollectionId = null)
        {
            var searchText = req.Text?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.Where(x => EF.Functions.ILike(x.Title, $"%{searchText}%"));

            var projectedQuery = query.Select(c => new
            {
                Id = c.Id,
                Collection = c,
                Relevance = string.IsNullOrEmpty(searchText) ? 2 :
                            c.Title.ToLower() == searchText.ToLower() ? 0 :
                            c.Title.ToLower().StartsWith(searchText.ToLower()) ? 1 : 2
            });

            projectedQuery = req.SortType switch
            {
                LessonSortType.Newest => projectedQuery.OrderBy(x => x.Relevance).ThenByDescending(x => x.Id),
                LessonSortType.Oldest => projectedQuery.OrderBy(x => x.Relevance).ThenBy(x => x.Id),
                LessonSortType.Popular => projectedQuery.OrderBy(x => x.Relevance).ThenByDescending(x => x.Collection.UserCollectionSettings.Count),
                _ => projectedQuery.OrderBy(x => x.Relevance).ThenByDescending(x => x.Id)
            };

            return await projectedQuery
                .Skip(req.Skip)
                .Take(req.Take)
                .Select(x => new ShortCollectionRawData
                {
                    Id = x.Collection.PublicId,
                    Title = x.Collection.Title,
                    LessonCount = x.Collection.CollectionLessons.Count,
                    CollectionCount = x.Collection.ChildCollections.Count,
                    ImageUrl = x.Collection.ImageUrl,
                    UpdatedAt = x.Collection.UpdatedAt,

                    IsAdded = lessonOrCollectionId.HasValue && (
                        x.Collection.CollectionLessons.Any(cl => cl.Lesson.PublicId == lessonOrCollectionId)
                        || x.Collection.ChildCollections.Any(child => child.PublicId == lessonOrCollectionId)),
                    OpenedAt = x.Collection.UserCollectionSettings
                        .Where(s => s.UserId == userId)
                        .Select(s => (DateTime?)s.OpenedAt)
                        .FirstOrDefault()
                })
                .ToListAsync(ct);
        }

        public async Task<Dictionary<Guid, int>> GetProgressForCollectionsAsync(long userId, List<Guid> collectionPublicIds, CancellationToken ct)
        {
            if (!collectionPublicIds.Any())
                return new Dictionary<Guid, int>();

            var rawData = await _dbContext.Collections
                .AsNoTracking()
                .Where(c => collectionPublicIds.Contains(c.PublicId))
                .Select(c => new
                {
                    c.PublicId,
                    DirectLessonIds = c.CollectionLessons.Select(cl => cl.LessonId).ToList(),
                    ChildLessonIds = c.ChildCollections.SelectMany(child => child.CollectionLessons.Select(cl => cl.LessonId)).ToList()
                })
                .ToListAsync(ct);

            var items = rawData.Select(d => new
            {
                d.PublicId,
                LessonIds = d.DirectLessonIds.Concat(d.ChildLessonIds).Distinct().ToList()
            }).ToList();

            var allLessonIds = items
                .SelectMany(d => d.LessonIds)
                .Distinct()
                .ToList();

            if (!allLessonIds.Any())
            {
                return collectionPublicIds.ToDictionary(id => id, _ => 0);
            }

            var lessonProgressDict = await _dbContext.UserLessonSettings
                .AsNoTracking()
                .Where(uls => uls.UserId == userId && allLessonIds.Contains(uls.LessonId))
                .ToDictionaryAsync(uls => uls.LessonId, uls => (int)uls.Progress, ct);

            var result = new Dictionary<Guid, int>();

            foreach (var item in items)
            {
                if (!item.LessonIds.Any())
                {
                    result[item.PublicId] = 0;
                    continue;
                }

                var totalSum = item.LessonIds
                    .Sum(lessonId => lessonProgressDict.TryGetValue(lessonId, out var progress) ? progress : 0);

                int averageProgress = (int)(totalSum / item.LessonIds.Count);
                result[item.PublicId] = averageProgress;
            }

            return result;
        }
    }
}
