using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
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

        public async Task<Collection?> GetByPublicIdWithSettingsAsync(Guid publicId, long userId, CancellationToken ct)
        {
            return await _dbContext.Collections
                .Include(c => c.UserCollectionSettings.Where(s => s.UserId == userId))
                .Include(c => c.User)
                    .ThenInclude(u => u.UserSettings)
                .FirstOrDefaultAsync(c => c.PublicId == publicId, ct);
        }

        public async Task<Collection> GetByPublicIdWithAllAccessAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections.Include(c => c.UserCollectionAccess).FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
        }

        public async Task<Collection?> GetByPublicIdWithParentAsync(Guid publicId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections.Include(c => c.ParentCollection).FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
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
                .AsSplitQuery()
                .Include(c => c.UserCollectionAccess)
                .Include(c => c.ChildCollections)
                .Include(c => c.ChildUserCollectionSubscriptions)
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
                .Include(c => c.ChildUserCollectionSubscriptions)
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
            _dbContext.UserCollectionSettings.Add(settings);
        }

        public async Task<Collection?> GetByPublicIdWithSubscriptionAsync(Guid publicId, long userId, CancellationToken cancellationToken)
        {
            return await _dbContext.Collections
                            .AsSplitQuery()
                            .Include(c => c.UserCollectionAccess.Where(a => a.UserId == userId))
                            .Include(c => c.UserCollectionSubscriptions.Where(a => a.UserId == userId))
                            .Include(c => c.ChildUserCollectionSubscriptions.Take(1))
                            .Include(c => c.ChildCollections.Take(1))
                            .FirstOrDefaultAsync(c => c.PublicId == publicId, cancellationToken);
        }

        public async Task AddUserCollectionSubscriptionAsync(UserCollectionSubscriptions subs, CancellationToken cancellationToken)
        {
            _dbContext.UserCollectionSubscriptions.Add(subs);
        }

        public async Task RemoveUserCollectionSubscription(UserCollectionSubscriptions subscription, CancellationToken ct)
        {
            _dbContext.UserCollectionSubscriptions.Remove(subscription);
        }

        public async Task ClearSubscribeLinks(long collectionId, CancellationToken ct)
        {
            var subscriptions = await _dbContext.UserCollectionSubscriptions.Where(s => s.CollectionId == collectionId).ToListAsync(ct);
            _dbContext.UserCollectionSubscriptions.RemoveRange(subscriptions);
        }

        public async Task<CollectionRawData?> GetCollectionRawDataAsync(Guid collectionId, long userId, CancellationToken ct)
        {
            var data = await _dbContext.Collections
                .AsNoTracking()
                .Where(c => c.PublicId == collectionId)
                .Select(c => new
                {
                    Raw = new CollectionRawData
                    {
                        Id = c.Id,
                        PublicId = c.PublicId,
                        Title = c.Title,
                        Description = c.Description,
                        ParentPublicId = c.UserId == userId
                            ? (c.ParentCollection != null ? (Guid?)c.ParentCollection.PublicId : null)
                            : c.UserCollectionSubscriptions
                                .Where(s => s.UserId == userId && s.ParentCollection != null)
                                .Select(s => (Guid?)s.ParentCollection!.PublicId)
                                .FirstOrDefault(),
                        CollectionCount = c.ChildCollections.Count + (c.UserId == userId
                            ? _dbContext.UserCollectionSubscriptions.Count(s => s.UserId == userId && s.ParentCollectionId == c.Id && (s.Collection.PrivacyType == PrivacyType.Public
                            || s.Collection.UserId == userId || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId)))
                            : 0),
                        LessonCount = c.CollectionLessons.Count,
                        PrivacyType = c.PrivacyType,
                        UserId = c.UserId,
                        AllowedUserIds = c.UserCollectionAccess.Select(uca => uca.UserId).ToList(),
                        TitleGuidResponse = c.CopyFrom != null && c.CopyFrom.PrivacyType == PrivacyType.Public ? new TitleGuidResponse() { Guid = c.CopyFrom.PublicId, Title = c.CopyFrom.Title } : null,

                        ImageUrl = c.ImageUrl,
                        AuthorId = c.User.PublicId,
                        AuthorName = c.User.Name ?? string.Empty,
                        AuthorUrl = c.User.PictureUrl ?? string.Empty,
                        IsAuthor = c.UserId == userId,

                        CreatedAt = c.CreatedAt,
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
                            IsAuthor = child.UserId == userId,
                            PrivacyType = child.PrivacyType,
                            Title = child.Title,
                            CollectionCount = child.ChildCollections.Count + (child.UserId == userId
                                ? _dbContext.UserCollectionSubscriptions.Count(s => s.UserId == userId && s.ParentCollectionId == child.Id && (s.Collection.PrivacyType == PrivacyType.Public
                                || s.Collection.UserId == userId || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId)))
                                : 0),
                            LessonCount = child.CollectionLessons.Count,
                            ImageUrl = child.ImageUrl,
                            IsSubscribe = false,
                            UpdatedAt = child.UpdatedAt,
                            OpenedAt = child.UserCollectionSettings
                                .Where(s => s.UserId == userId)
                                .Select(s => (DateTime?)s.OpenedAt)
                                .FirstOrDefault(),
                            ChildLessonPublicIds = child.CollectionLessons
                                .Select(cl => cl.Lesson.PublicId)
                                .ToList()
                        }).ToList()
                    },
                    SubscribedChildCollections = _dbContext.UserCollectionSubscriptions
                        .Where(s => s.UserId == userId && s.ParentCollectionId == c.Id)
                        .Where(s => s.Collection.PrivacyType == PrivacyType.Public || s.Collection.UserId == userId || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId))
                        .Select(s => new ChildCollectionRawData
                        {
                            PublicId = s.Collection.PublicId,
                            IsAuthor = s.Collection.UserId == userId,
                            PrivacyType = s.Collection.PrivacyType,
                            Title = s.Collection.Title,
                            CollectionCount = s.Collection.ChildCollections.Count,
                            LessonCount = s.Collection.CollectionLessons.Count,
                            ImageUrl = s.Collection.ImageUrl,
                            IsSubscribe = true,
                            UpdatedAt = s.Collection.UpdatedAt,
                            OpenedAt = s.Collection.UserCollectionSettings
                                .Where(st => st.UserId == userId)
                                .Select(st => (DateTime?)st.OpenedAt)
                                .FirstOrDefault(),
                            ChildLessonPublicIds = s.Collection.CollectionLessons
                                .Select(cl => cl.Lesson.PublicId)
                                .ToList()
                        }).ToList()
                })
                .FirstOrDefaultAsync(ct);

            if (data == null) return null;

            data.Raw.ChildCollections.AddRange(data.SubscribedChildCollections);

            var allLessonPublicIds = data.Raw.DirectLessonPublicIds
                .Concat(data.Raw.ChildCollections.SelectMany(ch => ch.ChildLessonPublicIds))
                .Distinct()
                .ToList();

            if (allLessonPublicIds.Count > 0)
            {
                var lessonFlags = await _dbContext.Lessons
                    .AsNoTracking()
                    .Where(l => allLessonPublicIds.Contains(l.PublicId) &&
                        (l.Privacy == PrivacyType.Public ||
                            l.UserId == userId ||
                            l.UserLessonAccess.Any(a => a.UserId == userId) ||
                            l.CollectionLessons.Any(cl =>
                                cl.Collection.UserId == l.UserId &&
                                (cl.Collection.PrivacyType == PrivacyType.Public ||
                                cl.Collection.UserId == userId ||
                                cl.Collection.UserCollectionAccess.Any(a => a.UserId == userId)))))
                    .Select(l => new { l.HasSentences, l.TopicId })
                    .ToListAsync(ct);

                data.Raw.HasSentences = lessonFlags.Any(l => l.HasSentences);
                data.Raw.HasWords = lessonFlags.Any(l => !l.HasSentences);
                data.Raw.HasLanguageAudio = lessonFlags.Any(l => l.TopicId == SystemTopicIds.Language);
                data.Raw.HasLanguageWordsAudio = lessonFlags.Any(l => l.TopicId == SystemTopicIds.Language && !l.HasSentences);
            }

            return data.Raw;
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
            var ownQuery = _dbContext.Collections
                .Where(c => c.UserId == userId && c.ParentCollectionId == null && c.Level == 0);

            var subQuery = _dbContext.UserCollectionSubscriptions
                .Where(s => s.UserId == userId && s.ParentCollectionId == null)
                .Where(s => s.Collection.PrivacyType == PrivacyType.Public
                         || s.Collection.UserId == userId
                         || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId))
                .Select(s => s.Collection);

            var concat = ownQuery.Concat(subQuery);

            return await concat
                .OrderByDescending(c => c.UserCollectionSubscriptions
                    .Where(s => s.UserId == userId)
                    .Select(s => (DateTime?)s.SignedAt)
                    .FirstOrDefault() ?? c.CreatedAt)
                .Skip(req.Skip)
                .Take(req.Take)
                .Select(c => new ShortCollectionRawData
                {
                    Id = c.PublicId,
                    Title = c.Title,
                    LessonCount = c.CollectionLessons.Count,
                    CollectionCount = c.ChildCollections.Count + (c.UserId == userId
                            ? _dbContext.UserCollectionSubscriptions.Count(s => s.UserId == userId && s.ParentCollectionId == c.Id && (s.Collection.PrivacyType == PrivacyType.Public
                            || s.Collection.UserId == userId || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId))) : 0),
                    UpdatedAt = c.UpdatedAt,
                    ImageUrl = c.ImageUrl,
                    IsSubscribe = c.UserId != userId,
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
                    CollectionCount = c.ChildCollections.Count + (c.UserId == userId
                            ? _dbContext.UserCollectionSubscriptions.Count(s => s.UserId == userId && s.ParentCollectionId == c.Id && (s.Collection.PrivacyType == PrivacyType.Public
                            || s.Collection.UserId == userId || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId))) : 0),
                    UpdatedAt = c.UpdatedAt,
                    ImageUrl = c.ImageUrl,
                    IsSubscribe = c.UserCollectionSubscriptions.Any(s => s.UserId == userId),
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
                    CollectionCount = c.ChildCollections.Count + (c.UserId == userId
                            ? _dbContext.UserCollectionSubscriptions.Count(s => s.UserId == userId && s.ParentCollectionId == c.Id && (s.Collection.PrivacyType == PrivacyType.Public
                            || s.Collection.UserId == userId || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId))) : 0),
                    UpdatedAt = c.UpdatedAt,
                    ImageUrl = c.ImageUrl,
                    IsSubscribe = c.UserCollectionSubscriptions.Any(s => s.UserId == userId),
                    OpenedAt = c.UserCollectionSettings.Where(s => s.UserId == userId).Select(s => (DateTime?)s.OpenedAt).FirstOrDefault()
                })
                .ToListAsync(ct);
        }

        public async Task<List<ShortCollectionRawData>> GetCollectionsBySearchRequestAsync(long userId, SearchRequest req, CancellationToken ct)
        {
            var query = _dbContext.Collections
                .AsNoTracking()
                .Where(c =>
                    c.PrivacyType == PrivacyType.Public
                    || c.UserId == userId
                    || c.UserCollectionAccess.Any(a => a.UserId == userId));

            if (req.InteractedOnly)
            {
                query = query.Where(c =>
                    c.UserCollectionSettings.Any(s => s.UserId == userId && s.OpenedAt != null));
            }

            var searchText = req.Text?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(x => EF.Functions.ILike(x.Title, $"%{searchText}%"));
            }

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
                LessonSortType.Popular => projectedQuery.OrderBy(x => x.Relevance)
                    .ThenByDescending(x => x.Collection.UserCollectionSettings.Count),
                _ => projectedQuery.OrderBy(x => x.Relevance).ThenByDescending(x => x.Id)
            };

            return await projectedQuery
                .Skip(req.Skip)
                .Take(req.Take)
                .Select(x => new ShortCollectionRawData
                {
                    Id = x.Collection.PublicId,
                    Title = x.Collection.Title,
                    ImageUrl = x.Collection.ImageUrl,
                    LessonCount = x.Collection.CollectionLessons.Count,
                    CollectionCount = x.Collection.ChildCollections.Count + (x.Collection.UserId == userId
                        ? _dbContext.UserCollectionSubscriptions.Count(s =>
                            s.UserId == userId &&
                            s.ParentCollectionId == x.Id &&
                            (s.Collection.PrivacyType == PrivacyType.Public
                             || s.Collection.UserId == userId
                             || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId)))
                        : 0),
                    UpdatedAt = x.Collection.UpdatedAt,
                    OpenedAt = x.Collection.UserCollectionSettings
                        .Where(s => s.UserId == userId)
                        .Select(s => s.OpenedAt)
                        .FirstOrDefault(),
                    IsSubscribe = x.Collection.UserCollectionSubscriptions
                        .Any(s => s.UserId == userId)
                })
                .ToListAsync(ct);
        }

        public async Task<List<SearchShortCollectionResponse>> GetMyCollectionsBySearchRequestAsync(long userId, SearchWithLessonOrCollectionRequest req, CancellationToken ct)
        {
            bool hasSubfolders = false;
            var targetId = req.SubscribeCollectionId ?? req.MoveCollectionId;

            if (targetId.HasValue)
            {
                hasSubfolders = await _dbContext.Collections
                    .AsNoTracking()
                    .AnyAsync(c => c.PublicId == targetId.Value
                                && c.Level == 0
                                && (c.ChildCollections.Any()
                                || c.ChildUserCollectionSubscriptions.Any()), ct);
            }

            if (req.MoveCollectionId.HasValue && hasSubfolders)
            {
                return [];
            }

            var query = _dbContext.Collections
                .AsNoTracking()
                .Where(c => c.UserId == userId);

            if (req.SubscribeCollectionId.HasValue)
            {
                var subId = req.SubscribeCollectionId.Value;

                query = query.Where(c =>
                    !c.ChildCollections.Any(cc => cc.PublicId == subId)
                    && (c.ChildUserCollectionSubscriptions.Any(s => s.Collection.PublicId == subId)
                        || (!hasSubfolders && c.Level == 0 && c.PublicId != subId)));
            }
            else if (req.MoveCollectionId.HasValue)
            {
                var moveId = req.MoveCollectionId.Value;

                query = query.Where(c =>
                    c.Level == 0
                    && c.PublicId != moveId
                    && !c.ChildCollections.Any(cc => cc.PublicId == moveId)
                );
            }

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
                LessonSortType.Popular => projectedQuery.OrderBy(x => x.Relevance)
                    .ThenByDescending(x => x.Collection.UserCollectionSettings.Count),
                _ => projectedQuery.OrderBy(x => x.Relevance).ThenByDescending(x => x.Id)
            };

            return await projectedQuery
                .Skip(req.Skip)
                .Take(req.Take)
                .Select(x => new SearchShortCollectionResponse
                {
                    Id = x.Collection.PublicId,
                    Title = x.Collection.Title,
                    ImageUrl = x.Collection.ImageUrl,
                    LessonCount = x.Collection.CollectionLessons.Count,
                    CollectionCount = x.Collection.ChildCollections.Count + (x.Collection.UserId == userId
                        ? _dbContext.UserCollectionSubscriptions.Count(s =>
                            s.UserId == userId &&
                            s.ParentCollectionId == x.Id &&
                            (s.Collection.PrivacyType == PrivacyType.Public
                             || s.Collection.UserId == userId
                             || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId)))
                        : 0),
                    IsAdded = (req.LessonOrCollectionId.HasValue && (x.Collection.CollectionLessons.Any(cl => cl.Lesson.PublicId == req.LessonOrCollectionId.Value)
                                    || x.Collection.ChildCollections.Any(cc => cc.PublicId == req.LessonOrCollectionId.Value)))
                               || (req.SubscribeCollectionId.HasValue
                                    && x.Collection.ChildUserCollectionSubscriptions.Any(cl => cl.Collection.PublicId == req.SubscribeCollectionId))
                })
                .ToListAsync(ct);
        }

        public async Task<List<SearchShortCollectionResponse>> GetAddableCollectionsAsync(long userId, SearchAddableCollectionsRequest req, CancellationToken ct)
        {
            var target = await _dbContext.Collections
                .AsNoTracking()
                .Where(c => c.PublicId == req.TargetCollectionId && c.UserId == userId)
                .Select(c => new { c.Id, c.Level })
                .FirstOrDefaultAsync(ct);

            if (target == null || target.Level > CollectionConstants.LastFolderLevelWithSubfolders)
                return [];

            var query = _dbContext.Collections
                .AsNoTracking()
                .Where(c => c.PublicId != req.TargetCollectionId);

            if (req.SourceType == AddableCollectionSourceType.MyCollectionsToMove)
            {
                query = query.Where(c =>
                    c.UserId == userId
                    && c.Level == 0
                    && c.ParentCollectionId == null
                    && !c.ChildCollections.Any()
                    && !c.ChildUserCollectionSubscriptions.Any());
            }
            else if (req.SourceType == AddableCollectionSourceType.InteractedCollections)
            {
                query = query.Where(c =>
                    c.UserCollectionSettings.Any(s => s.UserId == userId)
                    && (c.PrivacyType == PrivacyType.Public
                        || c.UserId == userId
                        || c.UserCollectionAccess.Any(a => a.UserId == userId))
                    && c.ParentCollectionId != target.Id
                    && !c.UserCollectionSubscriptions.Any(s => s.UserId == userId && s.ParentCollectionId == target.Id)
                    && !c.ChildCollections.Any()
                    && !c.ChildUserCollectionSubscriptions.Any());
            }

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
                LessonSortType.Popular => projectedQuery.OrderBy(x => x.Relevance)
                    .ThenByDescending(x => x.Collection.UserCollectionSettings.Count),
                _ => projectedQuery.OrderBy(x => x.Relevance).ThenByDescending(x => x.Id)
            };

            return await projectedQuery
                .Skip(req.Skip)
                .Take(req.Take)
                .Select(x => new SearchShortCollectionResponse
                {
                    Id = x.Collection.PublicId,
                    Title = x.Collection.Title,
                    LessonCount = x.Collection.CollectionLessons.Count,
                    CollectionCount = 0,
                    ImageUrl = x.Collection.ImageUrl,
                    IsAdded = req.SourceType == AddableCollectionSourceType.InteractedCollections
                        && x.Collection.UserCollectionSubscriptions.Any(s =>
                            s.UserId == userId &&
                            s.ParentCollectionId == target.Id)
                })
                .ToListAsync(ct);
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

        private async Task<List<ShortCollectionRawData>> ExecuteSearchPipelineAsync(IQueryable<Collection> query, long userId, SearchRequest req, CancellationToken ct)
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
                    CollectionCount = x.Collection.ChildCollections.Count + (x.Collection.UserId == userId
                            ? _dbContext.UserCollectionSubscriptions.Count(s => s.UserId == userId && s.ParentCollectionId == x.Id && (s.Collection.PrivacyType == PrivacyType.Public
                            || s.Collection.UserId == userId || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId))) : 0),
                    ImageUrl = x.Collection.ImageUrl,
                    UpdatedAt = x.Collection.UpdatedAt,
                    IsSubscribe = x.Collection.UserCollectionSubscriptions.Any(s => s.UserId == userId),

                    OpenedAt = x.Collection.UserCollectionSettings
                        .Where(s => s.UserId == userId)
                        .Select(s => (DateTime?)s.OpenedAt)
                        .FirstOrDefault()
                })
                .ToListAsync(ct);
        }

        public async Task<Dictionary<Guid, CollectionStatsDto>> GetStatsForCollectionsAsync(long userId, List<Guid> collectionPublicIds, bool includeFsrsStats, CancellationToken ct)
        {
            if (!collectionPublicIds.Any())
                return new Dictionary<Guid, CollectionStatsDto>();

            var rawTree = await _dbContext.Collections
                .AsNoTracking()
                .Where(c => collectionPublicIds.Contains(c.PublicId))
                .Select(c => new
                {
                    c.PublicId,
                    DirectLessonIds = c.CollectionLessons
                        .Where(cl => cl.Lesson.DeletedAt == null)
                        .Select(cl => cl.LessonId)
                        .ToList(),
                    ChildLessonIds = c.ChildCollections
                        .SelectMany(child => child.CollectionLessons
                            .Where(cl => cl.Lesson.DeletedAt == null)
                            .Select(cl => cl.LessonId))
                        .ToList(),
                    SubscribedChildLessonIds = c.UserId == userId
                        ? _dbContext.UserCollectionSubscriptions
                            .Where(s => s.UserId == userId && s.ParentCollectionId == c.Id)
                            .Where(s => s.Collection.PrivacyType == PrivacyType.Public || s.Collection.UserId == userId || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId))
                            .SelectMany(s => s.Collection.CollectionLessons
                                .Where(cl => cl.Lesson.DeletedAt == null)
                                .Select(cl => cl.LessonId))
                            .ToList()
                        : new List<long>()
                })
                .ToListAsync(ct);

            var collectionLessons = rawTree.Select(d => new
            {
                d.PublicId,
                LessonIds = d.DirectLessonIds
                    .Concat(d.ChildLessonIds)
                    .Concat(d.SubscribedChildLessonIds)
                    .Distinct()
                    .ToList()
            }).ToList();

            var allLessonIds = collectionLessons
                .SelectMany(x => x.LessonIds)
                .Distinct()
                .ToList();

            if (!allLessonIds.Any())
                return collectionPublicIds.ToDictionary(id => id, _ => new CollectionStatsDto());

            var lessonMetaDict = await _dbContext.Lessons
                .AsNoTracking()
                .Where(l => allLessonIds.Contains(l.Id))
                .Select(l => new
                {
                    l.Id,
                    l.CardsCount,
                    MemorizationProgress = l.UserLessonSettings
                        .Where(uls => uls.UserId == userId)
                        .Select(uls => (int?)uls.Progress)
                        .FirstOrDefault() ?? 0
                })
                .ToDictionaryAsync(x => x.Id, ct);

            var now = DateTime.UtcNow;

            var fsrsByLessonDict = includeFsrsStats
                ? await (
                    from card in _dbContext.Cards.AsNoTracking()
                    where allLessonIds.Contains(card.LessonId)
                    from cs in _dbContext.CardStatistics.AsNoTracking()
                        .Where(s => s.UserId == userId && (
                            (s.CardId != null && s.CardId == card.Id) ||
                            (s.CardId == null && card.TermId != null && card.DefinitionId != null
                             && s.TermId == card.TermId && s.DefinitionId == card.DefinitionId)
                        ))
                    group cs by card.LessonId into g
                    select new
                    {
                        LessonId = g.Key,
                        LearningCount = g.Count(cs => cs.Status == CardProgressStatusType.Learning),
                        ReviewCount = g.Count(cs => cs.Status == CardProgressStatusType.Review),
                        RelearningCount = g.Count(cs => cs.Status == CardProgressStatusType.Relearning),
                        DueCount = g.Count(cs =>
                            (cs.Status == CardProgressStatusType.Learning
                             || cs.Status == CardProgressStatusType.Review
                             || cs.Status == CardProgressStatusType.Relearning)
                            && cs.Due <= now)
                    }
                ).ToDictionaryAsync(x => x.LessonId, ct)
                : new();

            var result = new Dictionary<Guid, CollectionStatsDto>(collectionLessons.Count);

            foreach (var item in collectionLessons)
            {
                int lessonCount = item.LessonIds.Count;
                if (lessonCount == 0)
                {
                    result[item.PublicId] = new CollectionStatsDto();
                    continue;
                }

                int totalCards = 0;
                long weightedMemorizationSum = 0;
                int learningCount = 0;
                int reviewCount = 0;
                int relearningCount = 0;
                int dueCount = 0;

                foreach (var lessonId in item.LessonIds)
                {
                    if (lessonMetaDict.TryGetValue(lessonId, out var meta))
                    {
                        totalCards += meta.CardsCount;
                        weightedMemorizationSum += (long)meta.MemorizationProgress * meta.CardsCount;
                    }

                    if (includeFsrsStats && fsrsByLessonDict.TryGetValue(lessonId, out var fsrs))
                    {
                        learningCount += fsrs.LearningCount;
                        reviewCount += fsrs.ReviewCount;
                        relearningCount += fsrs.RelearningCount;
                        dueCount += fsrs.DueCount;
                    }
                }

                if (!includeFsrsStats || totalCards == 0)
                {
                    result[item.PublicId] = new CollectionStatsDto
                    {
                        LessonCount = lessonCount,
                        CardCount = totalCards
                    };
                    continue;
                }

                int activeCards = learningCount + reviewCount + relearningCount;
                int newCount = Math.Max(0, totalCards - activeCards);

                byte memorizationPct = (byte)Math.Clamp((int)Math.Round((double)weightedMemorizationSum / totalCards), 0, 100);
                int reviewPct = (int)Math.Round(reviewCount * 100.0 / totalCards);
                int learningPct = (int)Math.Round(learningCount * 100.0 / totalCards);
                int relearningPct = (int)Math.Round(relearningCount * 100.0 / totalCards);

                int totalFsrsPct = reviewPct + learningPct + relearningPct;
                if (totalFsrsPct > 100)
                {
                    int overflow = totalFsrsPct - 100;
                    if (reviewPct >= learningPct && reviewPct >= relearningPct) reviewPct -= overflow;
                    else if (learningPct >= relearningPct) learningPct -= overflow;
                    else relearningPct -= overflow;
                }

                result[item.PublicId] = new CollectionStatsDto
                {
                    LessonCount = lessonCount,
                    CardCount = totalCards,
                    FsrsDueCount = dueCount,
                    FsrsNewCount = newCount,
                    MasteryProgressPercent = new MasteryProgressPercentDto
                    {
                        Memorization = memorizationPct,
                        FsrsReview = (byte)Math.Clamp(reviewPct, 0, 100),
                        FsrsLearning = (byte)Math.Clamp(learningPct, 0, 100),
                        FsrsRelearning = (byte)Math.Clamp(relearningPct, 0, 100)
                    }
                };
            }

            return result;
        }

        public async Task RemoveSubscriptionAsync(long userId, long collectionId, long parentCollectionId, CancellationToken ct)
        {
            var sub = await _dbContext.UserCollectionSubscriptions
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.CollectionId == collectionId &&
                    s.ParentCollectionId == parentCollectionId, ct);

            if (sub != null)
                _dbContext.UserCollectionSubscriptions.Remove(sub);
        }

        public async Task<List<CollectionCardProjection>> GetCollectionCardsAsync(long userId, long collectionId, bool includeMemorizationType, CancellationToken ct)
        {
            var lessonIdsQuery = GetAccessibleCollectionLessonIdsQuery(userId, collectionId);

            return await _dbContext.Cards
                .AsNoTracking()
                .Where(c => lessonIdsQuery.Contains(c.LessonId))
                .Select(c => new CollectionCardProjection
                {
                    CardId = c.Id,
                    TermId = c.TermId,
                    DefinitionId = c.DefinitionId,
                    Term = c.Term != null ? c.Term.Text : null,
                    Definition = c.Definition != null ? c.Definition.Text : null,
                    TermImageUrl = c.TermImageUrl,
                    DefinitionImageUrl = c.DefinitionImageUrl,
                    TermWordCount = c.Term != null ? c.Term.WordsCount : 0,
                    DefinitionWordCount = c.Definition != null ? c.Definition.WordsCount : 0,
                    TopicId = c.Lesson.TopicId,
                    FromLanguage = c.Lesson.LanguageDirection != null ? c.Lesson.LanguageDirection.FromLanguage : null,
                    ToLanguage = c.Lesson.LanguageDirection != null ? c.Lesson.LanguageDirection.ToLanguage : null,
                    CustomTermAudioUrl = c.CustomTermAudioUrl,
                    CustomDefinitionAudioUrl = c.CustomDefinitionAudioUrl,
                    MemorizationType = includeMemorizationType
                        ? c.Lesson.UserLessonSettings
                            .Where(s => s.UserId == userId)
                            .Select(s => (LearningMemorizationType?)s.MemorizationType)
                            .FirstOrDefault() ?? LearningMemorizationType.Standard
                        : LearningMemorizationType.Standard,
                    TermAudios = c.Lesson.TopicId == SystemTopicIds.Language && c.Term != null
                        ? c.Term.CollocationAudios.Select(a => new ValueTuple<string, string>(a.SpeechLanguageCode, a.Url)).ToList()
                        : new List<ValueTuple<string, string>>(),
                    DefinitionAudios = c.Lesson.TopicId == SystemTopicIds.Language && c.Definition != null
                        ? c.Definition.CollocationAudios.Select(a => new ValueTuple<string, string>(a.SpeechLanguageCode, a.Url)).ToList()
                        : new List<ValueTuple<string, string>>()
                })
                .ToListAsync(ct);
        }

        private IQueryable<long> GetAccessibleCollectionLessonIdsQuery(long userId, long collectionId)
        {
            var directLessons = _dbContext.CollectionLessons
                .Where(cl => cl.CollectionId == collectionId)
                .Select(cl => cl.Lesson);

            var childFolderLessons = _dbContext.Collections
                .Where(c => c.ParentCollectionId == collectionId)
                .SelectMany(c => c.CollectionLessons)
                .Select(cl => cl.Lesson);

            var subscribedLessons = _dbContext.UserCollectionSubscriptions
                .Where(s => s.UserId == userId
                         && s.ParentCollectionId == collectionId
                         && (s.Collection.PrivacyType == PrivacyType.Public
                             || s.Collection.UserId == userId
                             || s.Collection.UserCollectionAccess.Any(a => a.UserId == userId)))
                .SelectMany(s => s.Collection.CollectionLessons)
                .Select(cl => cl.Lesson);

            return directLessons
                .Concat(childFolderLessons)
                .Concat(subscribedLessons)
                .Where(l => l.Privacy == PrivacyType.Public
                         || l.UserId == userId
                         || l.UserLessonAccess.Any(a => a.UserId == userId)
                         || l.CollectionLessons.Any(cl =>
                                cl.Collection.UserId == l.UserId &&
                                (cl.Collection.PrivacyType == PrivacyType.Public
                                 || cl.Collection.UserId == userId
                                 || cl.Collection.UserCollectionAccess.Any(a => a.UserId == userId))))
                .Select(l => l.Id)
                .Distinct();
        }
    }
}
