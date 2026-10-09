using Application.DTOs.Search.Requests;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class LessonRepository : ILessonRepository
    {
        private readonly AppDbContext _dbContext;

        public LessonRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        #region Lessons
        public async Task AddAsync(Lesson lesson, CancellationToken ct)
        {
            _dbContext.Add(lesson);
        }

        public async Task<Lesson?> GetByIdAsync(long id, CancellationToken ct)
        {
            return await _dbContext.Lessons.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<Lesson?> GetByPublicIdAsync(Guid publicLessonId, CancellationToken ct)
        {
            return await _dbContext.Lessons.FirstOrDefaultAsync(x => x.PublicId == publicLessonId, ct);
        }

        public async Task<Lesson?> GetByPublicWithDetailsAsync(long currentUserId, Guid publicLessonId, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .AsSplitQuery()
                .Include(x => x.User)
                .Include(x => x.Topic)
                .Include(x => x.CopyFrom)
                .Include(x => x.Cards.OrderBy(c => c.Index)).ThenInclude(x => x.Term).ThenInclude(x => x.CollocationAudios)
                .Include(x => x.Cards.OrderBy(c => c.Index)).ThenInclude(x => x.Definition).ThenInclude(x => x.CollocationAudios)
                .Include(x => x.LessonTags).ThenInclude(x => x.Tag)
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == currentUserId))
                .Include(x => x.UserLessonAccess.Where(s => s.UserId == currentUserId))
                .Include(x => x.CollectionLessons).ThenInclude(cl => cl.Collection).ThenInclude(c => c.UserCollectionAccess.Where(ca => ca.UserId == currentUserId))
                .FirstOrDefaultAsync(x => x.PublicId == publicLessonId, ct);
        }

        public async Task<Lesson?> GetByPublicIdWithAccessAsync(Guid publicLessonId, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .AsSplitQuery()
                .Include(x => x.UserLessonAccess)
                .FirstOrDefaultAsync(x => x.PublicId == publicLessonId, ct);
        }

        public async Task<List<Lesson>> GetByPublicIdsWithUserAccessAsync(long userId, List<Guid> publicLessonIds, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .AsSplitQuery()
                .Include(x => x.UserLessonAccess.Where(x => x.UserId == userId))
                .Include(x => x.CollectionLessons).ThenInclude(cl => cl.Collection).ThenInclude(c => c.UserCollectionAccess.Where(ca => ca.UserId == userId))
                .FilterByAccess(userId)
                .Where(x => publicLessonIds.Contains(x.PublicId))
                .ToListAsync(ct);
        }

        public async Task<List<Lesson>> GetLessonsByPublicIdsAsync(List<Guid> publicIds, CancellationToken ct)
        {
            if (publicIds.Count == 0) return [];
            return await _dbContext.Lessons.Where(x => publicIds.Contains(x.PublicId)).ToListAsync(ct);
        }
        #endregion

        #region Cards
        public async Task<Lesson?> GetByPublicIdAsyncWithCards(Guid publicLessonId, CancellationToken ct, long? userId = null)
        {
            return await _dbContext.Lessons
                .Include(x => x.Cards.OrderBy(c => c.Index)).ThenInclude(x => x.Term).ThenInclude(x => x.CollocationAudios)
                .Include(x => x.Cards.OrderBy(c => c.Index)).ThenInclude(x => x.Definition).ThenInclude(x => x.CollocationAudios)
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == userId))
                .Include(x => x.UserLessonAccess.Where(s => s.UserId == userId))
                .Include(x => x.CollectionLessons).ThenInclude(cl => cl.Collection).ThenInclude(c => c.UserCollectionAccess.Where(ca => ca.UserId == userId))
                .FirstOrDefaultAsync(x => x.PublicId == publicLessonId, ct);
        }

        public async Task<Lesson?> GeByPublicIdForFsrs(Guid publicLessonId, long userId, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .Include(x => x.User).ThenInclude(x => x.UserSettings)
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == userId))
                .Include(x => x.Cards.OrderBy(c => c.Index)).ThenInclude(x => x.Term).ThenInclude(x => x.CollocationAudios)
                .Include(x => x.Cards.OrderBy(c => c.Index)).ThenInclude(x => x.Definition).ThenInclude(x => x.CollocationAudios)
                .FirstOrDefaultAsync(x => x.PublicId == publicLessonId, ct);
        }
        #endregion

        #region Draft

        public async Task<List<LessonDraft>> GetDraftsListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            IQueryable<LessonDraft> query = _dbContext.LessonDrafts
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt);

            if (limit is > 0)
            {
                query = query.Take(limit.Value);
            }

            return await query.ToListAsync(ct);
        }
        #endregion

        #region LessonsList
        public async Task<List<Lesson>> GetListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = GetBaseLessonQuery(userId)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<Lesson>> GetListForProfileByUserIdAsync(long userId, long? whereFromUserId, int? limit, LessonSortType sortType, CancellationToken ct)
        {
            var query = GetBaseLessonQuery(userId)
                .Where(x => x.UserId == whereFromUserId)
                .ProfileFilterByAccess(userId)
                .OrderByDescending(x => x.CreatedAt);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<Lesson>> GetListByUserIdAsync(long userId, long? whereFromUserId, int? limit, LessonSortType sortType, CancellationToken ct)
        {
            var query = GetBaseLessonQuery(userId)
                .Where(x => x.UserId == whereFromUserId)
                .FilterByAccess(userId);

            query = sortType switch
            {
                LessonSortType.Newest => query.OrderByDescending(x => x.CreatedAt),
                LessonSortType.Oldest => query.OrderBy(x => x.CreatedAt),
                LessonSortType.Popular => query.OrderByDescending(x => x.TrendingScore),
                _ => query.OrderByDescending(x => x.CreatedAt)
            };

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<Lesson>> GetListByTitleAsync(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var searchText = searchRequest.Text.Trim();

            var query = GetBaseLessonQuery(userId).SearchFilterByAccess(userId);
            query = query.Where(x => EF.Functions.ILike(x.Title, $"%{searchText}%"));
            if (searchRequest.InteractedOnly)
                query = query.Where(x => x.UserLessonSettings.Any(s => s.UserId == userId));

            var result = query.Select(lesson => new
            {
                Lesson = lesson,
                Relevance =
                    lesson.Title.ToLower() == searchText.ToLower() ? 0 :
                    lesson.Title.ToLower().StartsWith(searchText.ToLower()) ? 1 : 2
            });

            result = searchRequest.SortType switch
            {
                LessonSortType.Newest => result.OrderBy(x => x.Relevance).ThenByDescending(x => x.Lesson.CreatedAt),
                LessonSortType.Oldest => result.OrderBy(x => x.Relevance).ThenBy(x => x.Lesson.CreatedAt),
                LessonSortType.Popular => result.OrderBy(x => x.Relevance).ThenByDescending(x => x.Lesson.TrendingScore),
                _ => result.OrderBy(x => x.Relevance).ThenByDescending(x => x.Lesson.CreatedAt)
            };

            return await ApplyLimitAndExecuteAsync(result.Select(x => x.Lesson), searchRequest.Take, searchRequest.Skip, ct);
        }

        public async Task<List<Lesson>> GetListByIdsAsync(long userId, List<Guid> ids, CancellationToken ct)
        {
            return await GetBaseLessonQuery(userId)
                .Include(x => x.CollectionLessons).ThenInclude(cl => cl.Collection).ThenInclude(c => c.UserCollectionAccess.Where(ca => ca.UserId == userId))
                .Where(x => ids.Contains(x.PublicId))
                .ToListAsync(ct);
        }

        public async Task<List<Lesson>> GetFavoriteListAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = GetBaseLessonQuery(userId)
            .FilterByAccess(userId)
            .Where(x => x.UserLessonSettings.Any(s => s.UserId == userId && s.IsFavorite))
            .OrderByDescending(x => x.CreatedAt);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<Lesson>> GetLatestListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = GetBaseLessonQuery(userId)
                .FilterByAccess(userId)
                .Where(x => x.UserLessonSettings.Any(s => s.UserId == userId && s.OpenedAt != null))

                .OrderByDescending(x => x.UserLessonSettings
                    .Where(s => s.UserId == userId)
                    .Max(s => (DateTime?)s.OpenedAt));

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<Lesson>> GetPopularListAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = GetBaseLessonQuery(userId)
                .Where(x => x.Privacy == PrivacyType.Public)
                .OrderByDescending(x => x.AllTimeScore)
                .ThenByDescending(x => x.CreatedAt);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<Lesson>> GetWeekPopularListAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = GetBaseLessonQuery(userId)
                .Where(x => x.Privacy == PrivacyType.Public)
                .OrderByDescending(x => x.TrendingScore)
                .ThenByDescending(x => x.CreatedAt);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }
        #endregion

        #region UserLessonSettings
        public async Task<Lesson?> GetByIdAsyncWithUserSettings(long id, long userId, CancellationToken ct)
        {
            return await _dbContext.Lessons
             .Include(x => x.UserLessonSettings.Where(s => s.UserId == userId))
             .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<Lesson?> GetByPublicIdAsyncWithUserSettings(Guid publicLessonId, long userId, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == userId))
                .FirstOrDefaultAsync(x => x.PublicId == publicLessonId, ct);
        }

        public async Task AddUserLessonSettingsAsync(UserLessonSettings userLessonSettings, CancellationToken ct)
        {
            _dbContext.Add(userLessonSettings);
        }

        public async Task UpdateAllScoresAsync(CancellationToken ct)
        {
            var weekAgo = DateTime.UtcNow.AddDays(-7);

            await _dbContext.Lessons
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(lesson => lesson.AllTimeScore,
                        lesson => _dbContext.UserLessonSettings
                            .Count(x => x.LessonId == lesson.Id))
                    .SetProperty(lesson => lesson.TrendingScore,
                        lesson => _dbContext.UserLessonSettings
                            .Count(x => x.LessonId == lesson.Id && x.OpenedAt >= weekAgo)
                ), ct);
        }
        #endregion

        private IQueryable<Lesson> GetBaseLessonQuery(long userId)
        {
            return _dbContext.Lessons
                .AsSplitQuery()
                .AsNoTracking()
                .Include(x => x.Topic)
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == userId))
                .Include(x => x.UserLessonAccess.Where(s => s.UserId == userId));
        }

        private async Task<List<Lesson>> ApplyLimitAndExecuteAsync(IQueryable<Lesson> query, int? take, CancellationToken ct)
        {
            if (take.HasValue && take.Value > 0)
            {
                query = query.Take(take.Value);
            }

            return await query.ToListAsync(ct);
        }

        private async Task<List<Lesson>> ApplyLimitAndExecuteAsync(IQueryable<Lesson> query, int? take, int? skip, CancellationToken ct)
        {
            if (skip.HasValue && skip.Value > 0)
            {
                query = query.Skip(skip.Value);
            }

            if (take.HasValue && take.Value > 0)
            {
                query = query.Take(take.Value);
            }

            return await query.ToListAsync(ct);
        }
    }

    public static class LessonQueryExtensions
    {
        public static IQueryable<Lesson> FilterByAccess(this IQueryable<Lesson> query, long userId)
        {
            return query.Where(x =>
                x.Privacy == PrivacyType.Public ||
                x.UserId == userId ||
                x.UserLessonAccess.Any(a => a.UserId == userId) ||

                x.CollectionLessons.Any(cl =>
                    cl.Collection.UserId == x.UserId &&
                    cl.Collection.PrivacyType != PrivacyType.Public &&
                    cl.Collection.UserCollectionAccess.Any(ca => ca.UserId == userId)
                )
            );
        }

        public static IQueryable<Lesson> ProfileFilterByAccess(this IQueryable<Lesson> query, long userId)
        {
            return query.Where(x =>
                x.Privacy == PrivacyType.Public ||
                x.Privacy == PrivacyType.ByPassword ||
                x.UserLessonAccess.Any(a => a.UserId == userId) ||

                x.CollectionLessons.Any(cl =>
                    cl.Collection.UserId == x.UserId &&
                    cl.Collection.PrivacyType != PrivacyType.Public &&
                    cl.Collection.UserCollectionAccess.Any(ca => ca.UserId == userId)
                )
            );
        }

        public static IQueryable<Lesson> SearchFilterByAccess(this IQueryable<Lesson> query, long userId)
        {
            return query.Where(x =>
                x.UserId == userId ||
                x.Privacy == PrivacyType.Public ||
                x.Privacy == PrivacyType.ByPassword ||
                x.UserLessonAccess.Any(a => a.UserId == userId) ||

                x.CollectionLessons.Any(cl =>
                    cl.Collection.UserId == x.UserId &&
                    cl.Collection.PrivacyType != PrivacyType.Public &&
                    cl.Collection.UserCollectionAccess.Any(ca => ca.UserId == userId)
                )
            );
        }
    }
}
