using Application.DTOs.Cards.Responses;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.DTOs.Tag.Responses;
using Application.DTOs.Topics.Responses;
using Application.DTOs.User.Response;
using Application.DTOs.Users.Responses;
using Application.Interfaces.Services;

namespace Application.Services
{
    public class SearchService : ISearchService
    {
        ILessonService _lessonService;
        ITopicService _topicService;
        ITagService _tagService;
        IUserService _userService;

        public SearchService(ILessonService lessonService, ITopicService topicService, ITagService tagService, IUserService userService)
        {   
            _lessonService = lessonService;
            _topicService = topicService;
            _tagService = tagService;
            _userService = userService;
        }

        public async Task<List<LessonsShortListResponse>> SearchLessonShortListAsync(long userId, SearchRequest request, CancellationToken ct)
        {
            return await _lessonService.GetLessonsShortListByTitleAsync(userId, request, ct);
        }

        public async Task<List<TopicSearchResponse>> SearchTopicShortListAsync(long userId, SearchRequest request, CancellationToken ct)
        {
            return await _topicService.GetTopicListByTextForSearchAsync(userId, request, ct);
        }

        public async Task<List<TagSearchResponse>> SearchTagShortListAsync(long userId, SearchRequest request, CancellationToken ct)
        {
            return await _tagService.GetTagListByTextForSearchAsync(userId, request, ct);
        }

        public async Task<List<ShortUserInfoResponse>> SearchUserShortListAsync(long userId, SearchRequest request, CancellationToken ct)
        {
            return await _userService.GetUsersBySearchRequestAsync(userId, request, ct);
        }

        public async Task<List<CardForSearchResponse>> SearchCollocationShortListAsync(long userId, SearchRequest request, CancellationToken ct)
        {
            return await _lessonService.GetCardsForSearchRequestAsync(userId, request, ct);
        }
    }
}
