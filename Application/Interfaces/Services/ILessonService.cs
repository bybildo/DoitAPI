using Application.DTOs.Cards.Request;
using Application.DTOs.Cards.Responses;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;

namespace Application.Interfaces.Services
{
    public interface ILessonService
    {
        Task<Guid> AddAsync(long userId, AddLessonRequest lessonRequest, CancellationToken ct);
        Task UpdateLessonAsync(long userId, UpdateLessonRequest lessonRequest, CancellationToken ct);
        Task MarkerDeleteLessonAsync(long userId, Guid lessonId, CancellationToken ct);
        Task<LessonResponse> GetLessonByIdAsync(long userId, Guid lessonId, CancellationToken ct);
        Task<List<CardResponse>> GetCardsByLessonIdAsync(long userId, Guid lessonId, CancellationToken ct);
        Task<FsrsSessionResponse> GetFsrsCardsByLessonIdAsync(long userId, GetFsrsCardsRequest request, CancellationToken ct);
        Task<List<CardForSearchResponse>> GetCardsForSearchRequestAsync(long userId, SearchRequest request, CancellationToken ct);
        Task UpdateCardsAudioAsync(long userId, Guid lessonId, List<UpdateCardsAudioDto> request, CancellationToken ct);
        Task AddLessonMemorizationAsync(long userId, UpdateLearningMemorizationRequest request, CancellationToken ct);
        Task AddOrUpdateDraftAsync(long userId, AddLessonDraftRequest request, CancellationToken ct);
        Task<LessonDraftResponse?> GetDraftAsync(long userId, Guid draftId, CancellationToken ct);
        Task DeleteDraftAsync(long userId, Guid draftId, CancellationToken ct);
        Task<string> UpdateLessonImageAsync(long userId, Guid lessonId, Stream image, CancellationToken ct);
        Task UpdateFavoriteAsync(long userId, UpdateFavoriteRequest request, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetLessonsShortListByMeAsync(long userId, int? limit, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetLessonsShortListByUserIdAsync(long userId, GetUserShortListRequest request, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetLessonsShortListByTitleAsync(long userId, SearchRequest searchRequest, CancellationToken ct);
        Task<List<AddableLessonShortListResponse>> GetAddableLessonsShortListByTitleAsync(long userId, SearchAddableLessonRequest request, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetLessonsShortListByIdsAsync(long userId, List<Guid> ids, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetDraftsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetFavoriteLessonsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetLatestLessonsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetAllTimePopularLessonsShortListAsync(long userId, int? limit, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetWeekPopularLessonsShortListAsync(long userId, int? limit, CancellationToken ct);
        Task AddCurrentQuoteAsync(long userId, long lessonId, double quote, CancellationToken ct);
        Task UpdateLessonScoresAsync(CancellationToken ct);
        Task<Guid> CopyLessonAsync(long userId, CopyLessonRequest request, CancellationToken ct);
        Task AddUserAccessToLessonAsync(long userId, Guid lessonId, List<string> usernames, CancellationToken ct);
        Task DeleteUserAccessAsync(long userId, Guid lessonId, List<Guid> usernames, CancellationToken ct);
        Task ClearAccess(long userId, Guid lessonId, CancellationToken ct);
        Task<PrivacySettingsResponse> GetPrivacySettingsAsync(long userId, Guid lessonId, CancellationToken ct);
        Task UpdateAccessAsync(long userId, Guid lessonId, List<Guid> accessUsers, CancellationToken ct);
        Task UpdatePasswordAsync(long userId, Guid lessonId, string password, CancellationToken ct);

        Task EmitateActivityAsync(int count, CancellationToken ct);
    }
}
