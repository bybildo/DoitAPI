using Application.DTOs.Cards.Request;
using Application.DTOs.Cards.Responses;
using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;

namespace WebApi.Controllers
{
    [Route("api/collections")]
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

        [HttpPost("toRoot/{collectionId:guid}")]
        public async Task<IActionResult> AddToCollection([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _collectionService.MoveToTheRoot(userId, collectionId, ct);
            return Ok();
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

        [HttpPost("imageUpdate")]
        [Consumes("multipart/form-data")]
        [Authorize]
        public async Task<IActionResult> ImageUpdate([FromForm] UploadCollectionImageRequest request, CancellationToken ct)
        {
            var allowedContentTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/webp" };

            if (request.ImageFile == null || request.ImageFile.Length == 0)
            {
                return BadRequest("The file was not transferred or is empty.");
            }

            if (!allowedContentTypes.Contains(request.ImageFile.ContentType))
            {
                return BadRequest("Invalid file format. Only JPG, PNG, and WebP are allowed.");
            }

            var userId = await GetUserIdAsync();

            var newImageUrl = await _collectionService.UpdateCollectionImageAsync(userId, request.CollectionId, request.ImageFile.OpenReadStream(), ct);

            return Ok(new { Url = newImageUrl });
        }

        [HttpPatch]
        [Authorize]
        public async Task<IActionResult> UpdateLessonInformation([FromBody] UpdateCollectionInformationRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _collectionService.UpdateCollectionInformation(userId, request, ct);
            return Ok();
        }
        #endregion

        #region Access
        [HttpGet("{collectionId:guid}/access")]
        [Authorize]
        public async Task<PrivacySettingsResponse> GetCollectionAccess([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _collectionService.GetPrivacySettingsAsync(userId, collectionId, ct);
        }

        [HttpPut("access")]
        [Authorize]
        public async Task<IActionResult> SetCollectionAccess([FromBody] SetPrivacyCollectionRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _collectionService.SetPrivacyAsync(userId, request, ct);
            return Ok();
        }

        [HttpPost("settings/updateFavorite")]
        [Authorize]
        public async Task<IActionResult> UpdateFavorite([FromBody] UpdateFavoriteRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _collectionService.UpdateFavoriteAsync(userId, request, ct);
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
        #endregion

        #region Subscription

        [HttpPatch("{parentId:guid}/subscribe/{collectionId:guid}")]
        [Authorize]
        public async Task<IActionResult> SubscribeToCollection([FromRoute] Guid parentId, [FromRoute] Guid collectionId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _collectionService.SubscribeToCollection(userId, collectionId, parentId, ct);
            return Ok();
        }

        [HttpPatch("{parentId:guid}/unsubscribe/{collectionId:guid}")]

        [Authorize]
        public async Task<IActionResult> UnsubscribeToCollection([FromRoute] Guid parentId, [FromRoute] Guid collectionId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _collectionService.UnsubscribeToCollection(userId, collectionId, parentId, ct);
            return Ok();
        }

        #endregion

        #region Cards
        [HttpGet("{collectionId:guid}/cards")]
        [AllowAnonymous]
        public async Task<List<CardResponse>> GetCards([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _collectionService.GetCardsByCollectionIdAsync(userId, collectionId, ct);
        }

        [HttpGet("cardsFSRS")]
        [AllowAnonymous]
        public async Task<FsrsSessionResponse> GetCardsFSRS([FromQuery] GetFsrsCardsRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _collectionService.GetFsrsCardsByCollectionIdAsync(userId, request, ct);
        }
        #endregion

    }
}
