using Application.DTOs.Cards.Responses;
using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.DTOs.Tag.Responses;
using Application.DTOs.Topics.Responses;
using Application.DTOs.User.Response;
using Application.DTOs.Users.Responses;

namespace Application.Interfaces.Services
{
    public interface ISearchService
    {
        Task<List<LessonsShortListResponse>> SearchLessonShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<TopicSearchResponse>> SearchTopicShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<TagSearchResponse>> SearchTagShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<ShortUserInfoResponse>> SearchUserShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<CardForSearchResponse>> SearchCollocationShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<SearchShortCollectionResponse>> SearchMyShortCollectionListAsync(long userId, SearchWithLessonOrCollectionRequest searchRequest, CancellationToken ct);
        Task<List<ShortCollectionResponse>> SearchCollectionShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<SearchShortCollectionResponse>> SearchAddableCollectionShortList(long userId, SearchAddableCollectionsRequest request, CancellationToken ct);
        Task<List<AddableLessonShortListResponse>> SearchAddableLessonsShortList(long userId, SearchAddableLessonRequest request, CancellationToken ct);
    }
}
