using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/collection")]
    public class CollectionController : BaseController
    {
        private readonly ICollectionService _collectionService;

        public CollectionController(ICollectionService collectionService)
        {
            _collectionService = collectionService;
        }

        #region Collection
        [HttpPost]
        public async Task<Guid> AddCollection([FromBody] AddCollectionRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _collectionService.AddCollectionAsync(userId, request, ct);
        }

        [HttpPost("copy/{collectionId:guid}")]
        public async Task<Guid> AddCollection([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _collectionService.CopyCollectionAsync(userId, collectionId, ct);
        }

        [HttpDelete("{collectionId:guid}")]
        public async Task<IActionResult> RemoveCollection([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _collectionService.DeleteCollectionAsync(userId, collectionId, ct);
            return Ok();
        }

        [HttpPost("items")]
        public async Task<Guid> AddToCollection([FromBody] UpdateCollectionItemRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _collectionService.AddToCollectionAsync(userId, request, ct);
        }

        [HttpDelete("items")]
        public async Task<IActionResult> RemoveFromCollection([FromBody] UpdateCollectionItemRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _collectionService.RemoveFromCollectionAsync(userId, request, ct);
            return Ok();
        }

        [HttpGet("{collectionId:guid}")]
        [AllowAnonymous]
        public async Task<CollectionResponse> GetCollection([FromRoute] Guid collectionId, CancellationToken ct)
        { 
            var userId = await GetUserIdAsync(true);
            return await _collectionService.GetCollectionAsync(userId, collectionId, ct);
        }
        #endregion

        #region Access
        [HttpGet("{collectionId:guid}/access")]
        public async Task<PrivacySettingsResponse> GetCollectionAccess([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _collectionService.GetPrivacySettingsAsync(userId, collectionId, ct);
        }

        [HttpPut("access")]
        public async Task<IActionResult> SetCollectionAccess([FromBody] SetPrivacyCollectionRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _collectionService.SetPrivacyAsync(userId, request, ct);
            return Ok();
        }
        #endregion

        #region CollectionList

        [HttpGet("my")]
        public async Task<List<ShortCollectionResponse>> GetMyCollections([FromQuery] PaginationRequest paginationRequest, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _collectionService.GetMyCollectionsAsync(userId, paginationRequest, ct);
        }

        [HttpGet("lastOpened")]
        public async Task<List<ShortCollectionResponse>> GetLastOpenCollections([FromQuery] PaginationRequest paginationRequest, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _collectionService.GetLastOpenCollectionsAsync(userId, paginationRequest, ct);
        }

        [HttpGet("user/{fromUserId:guid}")]
        [AllowAnonymous]
        public async Task<List<ShortCollectionResponse>> GetUserCollections([FromRoute] Guid fromUserId, [FromQuery] SearchRequest searchRequest, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _collectionService.GetUserCollectionsAsync(userId, fromUserId, searchRequest, ct);
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<List<ShortCollectionResponse>> GetCollectionsBySearch([FromQuery] SearchRequest searchRequest, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _collectionService.GetCollectionBySearchRequestAsync(userId, searchRequest, ct);
        }

        [HttpGet("searchMy")]
        public async Task<List<ShortCollectionResponse>> GetMyCollectionsBySearch([FromQuery] SearchWithLessonOrCollectionRequest searchRequest, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _collectionService.GetMyCollectionBySearchRequestAsync(userId, searchRequest, ct);
        }


        [HttpGet("searchOpen")]
        public async Task<List<ShortCollectionResponse>> GetOpenCollectionsBySearch([FromQuery] SearchRequest searchRequest, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _collectionService.GetMyCollectionByOpenAndSearchRequestAsync(userId, searchRequest, ct);
        }

        #endregion
    }
}
