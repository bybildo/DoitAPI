using Application.DTOs.Internal;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.Interfaces.Repositories;
using Application.Utils;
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

        public async Task<Lesson?> GeByPublicIdForFsrs(Guid publicLessonId, long userId, DateOnly today, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .AsSplitQuery()
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == userId))
                .Include(x => x.UserLessonActivities.Where(a => a.UserId == userId && a.Date == today))
                .Include(x => x.UserLessonAccess.Where(s => s.UserId == userId))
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
        public async Task<List<ShortLessonRawData>> GetListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = _dbContext.Lessons
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ProjectToShortRawData(userId);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<ShortLessonRawData>> GetListForProfileByUserIdAsync(long userId, long? whereFromUserId, int? limit, LessonSortType sortType, CancellationToken ct)
        {
            var query = _dbContext.Lessons
                .AsNoTracking()
                .Where(x => x.UserId == whereFromUserId)
                .ProfileFilterByAccess(userId)
                .OrderByDescending(x => x.CreatedAt)
                .ProjectToShortRawData(userId);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<ShortLessonRawData>> GetListByUserIdAsync(long userId, long? whereFromUserId, int? limit, LessonSortType sortType, CancellationToken ct)
        {
            var query = _dbContext.Lessons
                .AsNoTracking()
                .Where(x => x.UserId == whereFromUserId)
                .FilterByAccess(userId);

            query = sortType switch
            {
                LessonSortType.Newest => query.OrderByDescending(x => x.CreatedAt),
                LessonSortType.Oldest => query.OrderBy(x => x.CreatedAt),
                LessonSortType.Popular => query.OrderByDescending(x => x.TrendingScore),
                _ => query.OrderByDescending(x => x.CreatedAt)
            };

            return await ApplyLimitAndExecuteAsync(query.ProjectToShortRawData(userId), limit, ct);
        }

        public async Task<List<ShortLessonRawData>> GetListByTitleAsync(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var searchText = searchRequest.Text.Trim();

            var query = _dbContext.Lessons
                .AsNoTracking()
                .SearchFilterByAccess(userId)
                .Where(x => EF.Functions.ILike(x.Title, $"%{searchText}%"));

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

            var projected = result
                .Select(x => x.Lesson)
                .ProjectToShortRawData(userId);

            return await ApplyLimitAndExecuteAsync(projected, searchRequest.Take, searchRequest.Skip, ct);
        }

        public async Task<List<AddableLessonShortListResponse>> GetAddableListByTitle(long userId, SearchAddableLessonRequest searchRequest, CancellationToken ct)
        {
            var searchText = searchRequest.Text?.Trim() ?? string.Empty;

            var query = _dbContext.Lessons
                .AsNoTracking()
                .SearchFilterByAccess(userId)
                .Where(x => x.UserLessonSettings.Any(s => s.UserId == userId && s.OpenedAt != null));

            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.Where(x => EF.Functions.ILike(x.Title, $"%{searchText}%"));

            var projectedQuery = query.Select(lesson => new
            {
                Lesson = lesson,
                Relevance = string.IsNullOrEmpty(searchText) ? 2 :
                            lesson.Title.ToLower() == searchText.ToLower() ? 0 :
                            lesson.Title.ToLower().StartsWith(searchText.ToLower()) ? 1 : 2
            });

            projectedQuery = searchRequest.SortType switch
            {
                LessonSortType.Newest => projectedQuery.OrderBy(x => x.Relevance).ThenByDescending(x => x.Lesson.CreatedAt),
                LessonSortType.Oldest => projectedQuery.OrderBy(x => x.Relevance).ThenBy(x => x.Lesson.CreatedAt),
                LessonSortType.Popular => projectedQuery.OrderBy(x => x.Relevance).ThenByDescending(x => x.Lesson.TrendingScore),
                _ => projectedQuery.OrderBy(x => x.Relevance).ThenByDescending(x => x.Lesson.CreatedAt)
            };

            return await projectedQuery
                .Skip(searchRequest.Skip)
                .Take(searchRequest.Take)
                .Select(x => new AddableLessonShortListResponse
                {
                    Id = x.Lesson.PublicId,
                    Title = x.Lesson.Title,
                    CardsCount = x.Lesson.Cards.Count,
                    ImageUrl = x.Lesson.ImageUrl,
                    IsAdded = x.Lesson.CollectionLessons.Any(cl =>
                        cl.Collection.PublicId == searchRequest.TargetCollectionId)
                })
                .ToListAsync(ct);
        }

        public async Task<List<Lesson>> GetListByIdsAsync(long userId, List<Guid> ids, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .AsSplitQuery()
                .AsNoTracking()
                .Include(x => x.Topic)
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == userId))
                .Include(x => x.UserLessonAccess.Where(s => s.UserId == userId))
                .Include(x => x.CollectionLessons)
                    .ThenInclude(cl => cl.Collection)
                        .ThenInclude(c => c.UserCollectionAccess.Where(ca => ca.UserId == userId))
                .Where(x => ids.Contains(x.PublicId))
                .ToListAsync(ct);
        }

        public async Task<List<ShortLessonRawData>> GetFavoriteListAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = _dbContext.Lessons
                .AsNoTracking()
                .FilterByAccess(userId)
                .Where(x => x.UserLessonSettings.Any(s => s.UserId == userId && s.IsFavorite))
                .OrderByDescending(x => x.CreatedAt)
                .ProjectToShortRawData(userId);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<ShortLessonRawData>> GetLatestListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = _dbContext.Lessons
                .AsNoTracking()
                .FilterByAccess(userId)
                .Where(x => x.UserLessonSettings.Any(s => s.UserId == userId && s.OpenedAt != null))
                .OrderByDescending(x => x.UserLessonSettings
                    .Where(s => s.UserId == userId)
                    .Max(s => (DateTime?)s.OpenedAt))
                .ProjectToShortRawData(userId);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<ShortLessonRawData>> GetPopularListAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = _dbContext.Lessons
                .AsNoTracking()
                .Where(x => x.Privacy == PrivacyType.Public)
                .OrderByDescending(x => x.AllTimeScore)
                .ThenByDescending(x => x.CreatedAt)
                .ProjectToShortRawData(userId);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }

        public async Task<List<ShortLessonRawData>> GetWeekPopularListAsync(long userId, int? limit, CancellationToken ct)
        {
            var query = _dbContext.Lessons
                .AsNoTracking()
                .Where(x => x.Privacy == PrivacyType.Public)
                .OrderByDescending(x => x.TrendingScore)
                .ThenByDescending(x => x.CreatedAt)
                .ProjectToShortRawData(userId);

            return await ApplyLimitAndExecuteAsync(query, limit, ct);
        }
        #endregion

        #region UserLessonSettings
        public async Task<Lesson?> GetByIdAsyncWithUserSettings(long id, long userId, DateOnly today, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == userId))
                .Include(x => x.UserLessonActivities.Where(a => a.UserId == userId && a.Date == today))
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

        public async Task<Dictionary<long, LessonFsrsStatsDto>> GetFsrsStatsForLessonsAsync(long userId, List<ShortLessonRawData> lessons, CancellationToken ct)
        {
            if (lessons.Count == 0)
                return new Dictionary<long, LessonFsrsStatsDto>();

            var lessonIds = lessons.Select(l => l.InternalId).Distinct().ToList();
            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(now);

            var deadlinesByLessonDict = await _dbContext.UserLessonSettings
                .AsNoTracking()
                .Where(s => s.UserId == userId && lessonIds.Contains(s.LessonId) && s.Deadline != null)
                .ToDictionaryAsync(s => s.LessonId, s => s.Deadline!.Value, ct);

            var fsrsByLessonDict = await (
                from card in _dbContext.Cards.AsNoTracking()
                where lessonIds.Contains(card.LessonId)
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
                        && cs.Due <= now),
                    Stabilities = g.Select(cs => cs.Stability).ToList()
                }
            ).ToDictionaryAsync(x => x.LessonId, ct);

            var result = new Dictionary<long, LessonFsrsStatsDto>(lessons.Count);

            foreach (var lesson in lessons)
            {
                fsrsByLessonDict.TryGetValue(lesson.InternalId, out var fsrs);
                bool hasDeadline = deadlinesByLessonDict.TryGetValue(lesson.InternalId, out var deadline);

                DeadlineProgressPercentDto? deadlineProgress = null;
                if (hasDeadline)
                {
                    int deadlinePct = 0;

                    if (lesson.CardsCount > 0 && fsrs?.Stabilities is { Count: > 0 })
                    {
                        int sum = 0;
                        foreach (var stability in fsrs.Stabilities)
                        {
                            sum += FsrsDeadlineHelper.CalculateProgressValue(stability, deadline, today) ?? 0;
                        }

                        deadlinePct = sum / lesson.CardsCount;
                    }

                    deadlineProgress = new DeadlineProgressPercentDto
                    {
                        Deadline = deadline,
                        ProgressPercent = deadlinePct
                    };
                }

                if (lesson.CardsCount == 0)
                {
                    result[lesson.InternalId] = new LessonFsrsStatsDto
                    {
                        FsrsProgressPercent = new FsrsProgressPercentDto(),
                        DeadlineProgressPercent = deadlineProgress
                    };
                    continue;
                }

                int learningCount = fsrs?.LearningCount ?? 0;
                int reviewCount = fsrs?.ReviewCount ?? 0;
                int relearningCount = fsrs?.RelearningCount ?? 0;
                int dueCount = fsrs?.DueCount ?? 0;

                int activeCards = learningCount + reviewCount + relearningCount;
                int newCount = Math.Max(0, lesson.CardsCount - activeCards);

                int reviewPct = (int)Math.Round(reviewCount * 100.0 / lesson.CardsCount);
                int learningPct = (int)Math.Round(learningCount * 100.0 / lesson.CardsCount);
                int relearningPct = (int)Math.Round(relearningCount * 100.0 / lesson.CardsCount);

                int totalFsrsPct = reviewPct + learningPct + relearningPct;
                if (totalFsrsPct > 100)
                {
                    int overflow = totalFsrsPct - 100;
                    if (reviewPct >= learningPct && reviewPct >= relearningPct) reviewPct -= overflow;
                    else if (learningPct >= relearningPct) learningPct -= overflow;
                    else relearningPct -= overflow;
                }

                result[lesson.InternalId] = new LessonFsrsStatsDto
                {
                    FsrsDueCount = dueCount,
                    FsrsNewCount = newCount,
                    FsrsProgressPercent = new FsrsProgressPercentDto
                    {
                        FsrsReview = Math.Clamp(reviewPct, 0, 100),
                        FsrsLearning = Math.Clamp(learningPct, 0, 100),
                        FsrsRelearning = Math.Clamp(relearningPct, 0, 100)
                    },
                    DeadlineProgressPercent = deadlineProgress
                };
            }

            return result;
        }

        private async Task<List<T>> ApplyLimitAndExecuteAsync<T>(IQueryable<T> query, int? take, CancellationToken ct)
        {
            if (take.HasValue && take.Value > 0)
            {
                query = query.Take(take.Value);
            }

            return await query.ToListAsync(ct);
        }

        private async Task<List<T>> ApplyLimitAndExecuteAsync<T>(IQueryable<T> query, int? take, int? skip, CancellationToken ct)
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

        public async Task<bool> IsLessonAlreadyInUserExistAsync(long userId, string title, CancellationToken ct)
        {
            var normalizedTitle = title.Trim().ToLower();

            return await _dbContext.Lessons.AnyAsync(l => l.UserId == userId && l.Title.Trim().ToLower() == normalizedTitle, ct);
        }

        public async Task<HashSet<string>> GetDistinctLanguagesAsync(long userId, CancellationToken ct)
        {
            var userLessons = _dbContext.Lessons
                .Where(l => l.UserId == userId
                            && l.DeletedAt == null
                            && l.LanguageDirection != null);

            var fromLanguages = userLessons
                .Select(l => l.LanguageDirection!.FromLanguage.ToLower())
                .Where(lang => !string.IsNullOrEmpty(lang));

            var toLanguages = userLessons
                .Select(l => l.LanguageDirection!.ToLanguage.ToLower())
                .Where(lang => !string.IsNullOrEmpty(lang));

            var result = await fromLanguages
                .Union(toLanguages)
                .ToListAsync(ct);

            return result.ToHashSet(StringComparer.OrdinalIgnoreCase);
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

        public static IQueryable<ShortLessonRawData> ProjectToShortRawData(this IQueryable<Lesson> query, long userId)
        {
            return query.Select(x => new ShortLessonRawData
            {
                InternalId = x.Id,
                Id = x.PublicId,
                Title = x.Title,
                ImageUrl = x.ImageUrl,
                Topic = x.Topic.Name,
                CardsCount = x.CardsCount,
                UpdatedAt = x.UpdatedAt,
                IsHavePictures = x.IsHavePictures,
                Deadline = x.UserLessonSettings
                    .Where(s => s.UserId == userId)
                    .Select(s => (DateOnly?)s.Deadline)
                    .FirstOrDefault(),
                OpenedAt = x.UserLessonSettings
                    .Where(s => s.UserId == userId)
                    .Select(s => (DateTime?)s.OpenedAt)
                    .FirstOrDefault()
            });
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
