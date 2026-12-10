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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/search")]
    public class SearchController : BaseController
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        [HttpGet("lesson")]
        [AllowAnonymous]
        public async Task<List<LessonsShortListResponse>> SearchLessonShortList([FromQuery] SearchRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _searchService.SearchLessonShortListAsync(userId, request, ct);
        }

        [HttpGet("topic")]
        [AllowAnonymous]
        public async Task<List<TopicSearchResponse>> SearchTopicShortList([FromQuery] SearchRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _searchService.SearchTopicShortListAsync(userId, request, ct);
        }

        [HttpGet("tag")]
        [AllowAnonymous]
        public async Task<List<TagSearchResponse>> SearchTagShortList([FromQuery] SearchRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _searchService.SearchTagShortListAsync(userId, request, ct);
        }

        [HttpGet("user")]
        [AllowAnonymous]
        public async Task<List<ShortUserInfoResponse>> SearchUserShortList([FromQuery] SearchRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _searchService.SearchUserShortListAsync(userId, request, ct);
        }


        [HttpGet("collocation")]
        [AllowAnonymous]
        public async Task<List<CardForSearchResponse>> SearchСollocationShortList([FromQuery] SearchRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _searchService.SearchCollocationShortListAsync(userId, request, ct);
        }

        [HttpGet("collection")]
        [AllowAnonymous]
        public async Task<List<ShortCollectionResponse>> SearchCollectionShortListAsync([FromQuery] SearchRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _searchService.SearchCollectionShortListAsync(userId, request, ct);
        }

        [HttpGet("myCollection")]
        [Authorize]
        public async Task<List<SearchShortCollectionResponse>> SearchMyCollectionShortList([FromQuery] SearchWithLessonOrCollectionRequest searchRequest, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _searchService.SearchMyShortCollectionListAsync(userId, searchRequest, ct);
        }

        [HttpGet("addableToCollection/collection")]
        [Authorize]
        public async Task<List<SearchShortCollectionResponse>> SearchAddableCollectionShortList([FromQuery] SearchAddableCollectionsRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _searchService.SearchAddableCollectionShortList(userId, request, ct);
        }

        [HttpGet("addableToCollection/lesson")]
        [Authorize]
        public async Task<List<AddableLessonShortListResponse>> SearchAddableLessonShortList([FromQuery] SearchAddableLessonRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _searchService.SearchAddableLessonsShortList(userId, request, ct);
        }
    }
}