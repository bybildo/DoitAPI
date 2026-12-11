using Application.DTOs.Cards.Request;
using Application.DTOs.Cards.Responses;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;

namespace WebApi.Controllers
{

    [Route("api/lessons")]
    public class LessonsController : BaseController
    {
        ILessonService _lessonService;
        public LessonsController(ILessonService lessonService)
        {
            _lessonService = lessonService;
        }

        #region Lesson
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Add([FromBody] AddLessonRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            Guid lessonId = await _lessonService.AddAsync(userId, request, ct);
            return Ok(lessonId);
        }

        // Видача урокуі випадковим користувачам
        //[HttpPost("list")]
        //[Authorize]
        //public async Task<IActionResult> AddMasive([FromBody] AddLessonRequest[] requests, CancellationToken ct)
        //{
        //    Random random = new Random();
        //    var exceptions = new List<string>();

        //    foreach (var request in requests)
        //    {
        //        try
        //        {
        //            var userId = random.Next(4, 7);
        //            Guid lessonId = await _lessonService.AddAsync(userId, request, ct);
        //        }
        //        catch (Exception ex)
        //        {
        //            exceptions.Add(ex.Message);
        //        }
        //    }

        //    if (exceptions.Count > 0)
        //        return BadRequest(exceptions);
        //    return Ok();
        //}

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> Update([FromBody] UpdateLessonRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.UpdateLessonAsync(userId, request, ct);
            return Ok(request.FromLessonId);
        }

        [HttpDelete("{lessonId:guid}")]
        [Authorize]
        public async Task<IActionResult> Delete([FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.MarkerDeleteLessonAsync(userId, lessonId, ct);
            return Ok();
        }

        [HttpGet("{lessonId:guid}")]
        [AllowAnonymous]
        public async Task<LessonResponse> Get([FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _lessonService.GetLessonByIdAsync(userId, lessonId, ct);
        }

        [HttpPost("imageUpdate")]
        [Consumes("multipart/form-data")]
        [Authorize]
        public async Task<IActionResult> ImageUpdate([FromForm] UploadLessonImageRequest request, CancellationToken ct)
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

            var newImageUrl = await _lessonService.UpdateLessonImageAsync(
                userId,
                request.LessonId,
                request.ImageFile.OpenReadStream(),
                ct);

            return Ok(new { Url = newImageUrl });
        }

        [HttpPost("copy")]
        [Authorize]
        public async Task<IActionResult> Copy([FromBody] CopyLessonRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            var lessonId = await _lessonService.CopyLessonAsync(userId, request, ct);
            return Ok(lessonId);
        }
        #endregion

        #region Cards
        [HttpGet("{lessonId:guid}/cards")]
        [AllowAnonymous]
        public async Task<List<CardResponse>> GetCards([FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _lessonService.GetCardsByLessonIdAsync(userId, lessonId, ct);
        }

        [HttpGet("cardsFSRS")]
        [AllowAnonymous]
        public async Task<FsrsSessionResponse> GetCardsFSRS([FromQuery] GetFsrsCardsRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _lessonService.GetFsrsCardsByLessonIdAsync(userId, request, ct);
        }

        [HttpPost("cardsAudioUpdate")]
        [Consumes("multipart/form-data")]
        [Authorize]
        [RequestSizeLimit(50 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 50 * 1024 * 1024)]
        public async Task<IActionResult> CardsAudioUpdate([FromForm] UploadCardsAudioUpdate request, CancellationToken ct)
        {
            if (request.Files.Count == 0 || request.Indexes.Count != request.Files.Count || request.Sides.Count != request.Files.Count)
            {
                return BadRequest("Indexes, sides, and files lists must be non-empty and have the same length.");
            }


            const long maxFileSize = 5 * 1024 * 1024;

            var allowedContentTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "audio/mpeg",
                "audio/mp3",
                "audio/wav",
                "audio/webm",
                "audio/ogg",
                "audio/mp4",
                "audio/aac"
            };

            var audioItems = new List<UpdateCardsAudioDto>();

            for (int i = 0; i < request.Files.Count; i++)
            {
                var file = request.Files[i];

                var contentType = file.ContentType.Split(';')[0].Trim();
                if (!allowedContentTypes.Contains(contentType))
                {
                    return BadRequest($"Invalid file format at index {i}.");
                }

                if (file == null || file.Length == 0)
                {
                    return BadRequest($"File at index {i} is empty.");
                }

                if (file.Length > maxFileSize)
                {
                    return BadRequest($"File at index {i} exceeds the 5 MB limit.");
                }

                if (!allowedContentTypes.Contains(file.ContentType))
                {
                    return BadRequest($"Invalid file format at index {i}.");
                }

                audioItems.Add(new UpdateCardsAudioDto(request.Indexes[i], request.Sides[i], file.OpenReadStream()));
            }

            var userId = await GetUserIdAsync();

            await _lessonService.UpdateCardsAudioAsync(userId, request.LessonId, audioItems, ct);

            return Ok();
        }
        #endregion

        #region Draft
        [HttpPost("drafts")]
        [Authorize]
        public async Task<IActionResult> AddLessonDraft([FromBody] AddLessonDraftRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.AddOrUpdateDraftAsync(userId, request, ct);
            return Ok();
        }

        [HttpGet("drafts/{draftId:guid}")]
        [Authorize]
        public async Task<LessonDraftResponse> AddLessonDraft([FromRoute] Guid draftId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _lessonService.GetDraftAsync(userId, draftId, ct);
        }

        [HttpDelete("drafts/{draftId:guid}")]
        [Authorize]
        public async Task<IActionResult> DeleteLessonDraft([FromRoute] Guid draftId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.DeleteDraftAsync(userId, draftId, ct);
            return Ok();
        }
        #endregion

        #region LessonsList

        [HttpGet("list/myShortList")]
        [Authorize]
        public async Task<List<LessonsShortListResponse>> GetShortList([FromQuery] int? limit, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _lessonService.GetLessonsShortListByMeAsync(userId, limit, ct);
        }

        [HttpPost("list/userShortList")]
        [AllowAnonymous]
        public async Task<List<LessonsShortListResponse>> GetUserShortList([FromBody] GetUserShortListRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _lessonService.GetLessonsShortListByUserIdAsync(userId, request, ct);
        }

        [HttpGet("list/myDraftList")]
        [Authorize]
        public async Task<List<LessonsShortListResponse>> GetDraftList([FromQuery] int? limit, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _lessonService.GetDraftsShortListByUserIdAsync(userId, limit, ct);
        }

        [HttpGet("list/favoriteShortList")]
        [Authorize]
        public async Task<List<LessonsShortListResponse>> GetFavoriteShortList([FromQuery] int? limit, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _lessonService.GetFavoriteLessonsShortListByUserIdAsync(userId, limit, ct);
        }

        [HttpGet("list/latestShortList")]
        [Authorize]
        public async Task<List<LessonsShortListResponse>> GetLatestShortList([FromQuery] int? limit, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _lessonService.GetLatestLessonsShortListByUserIdAsync(userId, limit, ct);
        }

        [HttpGet("list/allPopularShortList")]
        [AllowAnonymous]
        public async Task<List<LessonsShortListResponse>> GetAllTimePopularShortList([FromQuery] int? limit, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _lessonService.GetAllTimePopularLessonsShortListAsync(userId, limit, ct);
        }

        [HttpGet("list/weekPopularShortList")]
        [AllowAnonymous]
        public async Task<List<LessonsShortListResponse>> GetWeekPopularShortList([FromQuery] int? limit, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _lessonService.GetWeekPopularLessonsShortListAsync(userId, limit, ct);
        }
        #endregion

        #region UserLessonSettings
        [HttpPost("settings/updateMemorization")]
        [Authorize]
        public async Task<IActionResult> AddMemorization([FromBody] UpdateLearningMemorizationRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.AddLessonMemorizationAsync(userId, request, ct);
            return Ok();
        }

        [HttpPost("settings/updateFavorite")]
        [Authorize]
        public async Task<IActionResult> UpdateFavorite([FromBody] UpdateFavoriteRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.UpdateFavoriteAsync(userId, request, ct);
            return Ok();
        }

        //Видалити в майбутньому
        [HttpGet("activityEmitate")]
        [AllowAnonymous]
        public async Task<IActionResult> ActivityEmitate([FromQuery] int count, CancellationToken ct)
        {
            await _lessonService.EmitateActivityAsync(count, ct);
            return Ok();
        }
        #endregion

        #region PrivacySettings
        [HttpGet("{lessonId:guid}/privacySettings")]
        [Authorize]
        public async Task<PrivacySettingsResponse> GetPrivacySettings([FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _lessonService.GetPrivacySettingsAsync(userId, lessonId, ct);
        }

        [HttpPut("{lessonId:guid}/updateUserAccess")]
        [Authorize]        
        public async Task<IActionResult> UpdateUserAccess([FromBody] UpdateUserAccessRequest request, [FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.UpdateAccessAsync(userId, lessonId, request.UserIds, ct);
            return Ok();
        }

        [HttpPut("{lessonId:guid}/updatePasswordAccess")]
        [Authorize]
        public async Task<IActionResult> UpdatePasswordAccess([FromBody] UpdateLessonPasswordRequest request, [FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.UpdatePasswordAsync(userId, lessonId, request.Password, ct);
            return Ok();
        }

        #endregion
    }
}
