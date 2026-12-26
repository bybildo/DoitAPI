using Application.DTOs.Internal;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface ILessonRepository
    {
        Task AddAsync(Lesson lesson, CancellationToken ct);
        Task<Lesson?> GetByPublicIdAsync(Guid publicLessonId, CancellationToken ct);
        Task<Lesson?> GetByIdAsyncWithUserSettings(long id, long userId, DateOnly today, CancellationToken ct);
        Task<Lesson?> GeByPublicIdForFsrs(Guid publicLessonId, long userId, DateOnly today, CancellationToken ct);
        Task<Lesson?> GetByPublicIdAsyncWithUserSettings(Guid publicLessonId, long userId, CancellationToken ct);
        Task<Lesson?> GetByPublicWithDetailsAsync(long currentUserId, Guid publicLessonId, CancellationToken ct);
        Task<Lesson?> GetByPublicIdWithAccessAsync(Guid publicLessonId, CancellationToken ct);
        Task<List<Lesson>> GetByPublicIdsWithUserAccessAsync(long userId, List<Guid> publicLessonIds, CancellationToken ct);
        Task<Lesson?> GetByPublicIdAsyncWithCards(Guid publicLessonId, CancellationToken ct, long? userId = null);
        Task<List<Lesson>> GetLessonsByPublicIdsAsync(List<Guid> publicIds, CancellationToken ct);
        Task<List<Lesson>> GetListByIdsAsync(long userId, List<Guid> ids, CancellationToken ct);
        Task AddUserLessonSettingsAsync(UserLessonSettings userLessonSettings, CancellationToken ct);
        Task<List<ShortLessonRawData>> GetListByUserIdAsync(long userId, int? limit, CancellationToken ct);
        Task<List<ShortLessonRawData>> GetListByUserIdAsync(long userId, long? whereFromUserId, int? limit, LessonSortType sortType, CancellationToken ct);
        Task<List<ShortLessonRawData>> GetListByTitleAsync(long userId, SearchRequest searchRequest, CancellationToken ct);
        Task<List<AddableLessonShortListResponse>> GetAddableListByTitle(long userId, SearchAddableLessonRequest searchRequest, CancellationToken ct);
        Task<List<LessonDraft>> GetDraftsListByUserIdAsync(long userId, int? limit, CancellationToken ct);
        Task<List<ShortLessonRawData>> GetFavoriteListAsync(long userId, int? limit, CancellationToken ct);
        Task<List<ShortLessonRawData>> GetLatestListByUserIdAsync(long userId, int? limit, CancellationToken ct);
        Task<List<ShortLessonRawData>> GetPopularListAsync(long userId, int? limit, CancellationToken ct);
        Task<List<ShortLessonRawData>> GetWeekPopularListAsync(long userId, int? limit, CancellationToken ct);
        Task<Dictionary<long, LessonFsrsStatsDto>> GetFsrsStatsForLessonsAsync(long userId, List<ShortLessonRawData> lessons, CancellationToken ct);
        Task UpdateAllScoresAsync(CancellationToken ct);
        Task<bool> IsLessonAlreadyInUserExistAsync(long userId, string title, CancellationToken ct);
        Task<HashSet<string>> GetDistinctLanguagesAsync(long userId, CancellationToken ct);
    }
}