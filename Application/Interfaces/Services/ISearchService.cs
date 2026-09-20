using Application.DTOs.Cards.Responses;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.DTOs.Tag.Responses;
using Application.DTOs.Topics.Responses;
using Application.DTOs.User.Response;

namespace Application.Interfaces.Services
{
    public interface ISearchService
    {
        Task<List<LessonsShortListResponse>> SearchLessonShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<TopicSearchResponse>> SearchTopicShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<TagSearchResponse>> SearchTagShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<ProfileUserInfoResponse>> SearchUserShortListAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<CardForSearchResponse>> SearchCollocationShortListAsync(long userId, SearchRequest request, CancellationToken ct);
    }
}
