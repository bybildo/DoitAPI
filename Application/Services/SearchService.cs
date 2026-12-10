using Application.DTOs.Cards.Responses;
using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.DTOs.Tag.Responses;
using Application.DTOs.Topics.Responses;
using Application.DTOs.Users.Responses;
using Application.Interfaces.Services;
using System.Security.AccessControl;

namespace Application.Services
{
    public class SearchService : ISearchService
    {
        ILessonService _lessonService;
        ITopicService _topicService;
        ITagService _tagService;
        IUserService _userService;
        ICollectionService _collectionService;

        public SearchService(ILessonService lessonService, ITopicService topicService, ITagService tagService, IUserService userService, ICollectionService collectionService)
        {   
            _lessonService = lessonService;
            _topicService = topicService;
            _tagService = tagService;
            _userService = userService;
            _collectionService = collectionService;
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

        public async Task<List<ShortCollectionResponse>> SearchCollectionShortListAsync(long userId, SearchRequest request, CancellationToken ct)
        {
            return await _collectionService.GetCollectionBySearchRequestAsync(userId, request, ct);
        }

        public async Task<List<SearchShortCollectionResponse>> SearchMyShortCollectionListAsync(long userId, SearchWithLessonOrCollectionRequest searchRequest, CancellationToken ct)
        {
            return await _collectionService.GetMyCollectionBySearchRequestAsync(userId, searchRequest, ct);
        }

        public async Task<List<SearchShortCollectionResponse>> SearchAddableCollectionShortList(long userId, SearchAddableCollectionsRequest request, CancellationToken ct)
        {
            return await _collectionService.GetAddableCollectionsBySearchRequestAsync(userId, request, ct);
        }

        public async Task<List<AddableLessonShortListResponse>> SearchAddableLessonsShortList(long userId, SearchAddableLessonRequest request, CancellationToken ct)
        {
            return await _lessonService.GetAddableLessonsShortListByTitleAsync(userId, request, ct);
        }
    }
}
