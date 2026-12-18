using Application.DTOs.External.FileStorage;
using Application.DTOs.User.Request;
using Application.DTOs.User.Response;
using Application.Interfaces.Services;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;

namespace WebApi.Controllers
{
    [Route("api/user")]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IFileStorageService _fileStorageService;

        public UserController(IUserService userService, IFileStorageService fileStorageService)
        {
            _userService = userService;
            _fileStorageService = fileStorageService;
        }

        [HttpGet("myInfo")]
        [Authorize]
        public async Task<MyUserInfoResponse> GetMyFullInfo(CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _userService.GetMyUserInfoAsync(userId, ct);
        }

        [HttpGet("Info/{userId:guid}")]
        [AllowAnonymous]
        public async Task<ProfileUserInfoResponse> GetUserInfo([FromRoute] Guid userId, CancellationToken ct)
        {
            return await _userService.GetProfileUserInfoAsync(userId, ct);
        }

        [HttpGet("settings")]
        [Authorize]
        public async Task<ActionResult<UserSettingsResponse>> GetUserSettings(CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            var response = await _userService.GetUserSettingAsync(userId, ct);
            return Ok(response);
        }

        [HttpPatch("settings")]
        [Authorize]
        public async Task<IActionResult> UpdateUserSettings([FromBody] UpdateUserSettingsRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _userService.UpdateUserSettingAsync(userId, request, ct);
            return NoContent();
        }

        #region Streak
        [HttpGet("streak/toolbar")]
        [Authorize]
        public async Task<FlameToolbarResponse> GetStreakToolbarResponse(CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _userService.GetToolbarStreakResponse(userId, ct);
        }

        [HttpGet("streak/{publicUserId:guid?}")]
        [Authorize]
        public async Task<FlameProfileResponse> GetProfileStreakResponse([FromRoute] Guid? publicUserId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _userService.GetProfileStreakResponse(userId, publicUserId, ct);
        }

        [HttpGet("streak/calendar")]
        [Authorize]
        public async Task<List<CalendarFlameStatusResponse>> GetProfileCalendarStreakResponse([FromQuery] DateOnly date, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _userService.GetProfileCalendarStreakResponse(userId, date, ct);
        }
        #endregion

        #region Update My Info
        [HttpPut("name")]
        [Authorize]
        public async Task<IActionResult> UpdateName([FromBody] UpdateNameRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _userService.UpdateNameAsync(userId, request, ct);
            return Ok();
        }

        [HttpPut("username")]
        [Authorize]
        public async Task<IActionResult> UpdateUsername([FromBody] UpdateUsernameRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _userService.UpdateUsernameAsync(userId, request, ct);
            return Ok();
        }

        [HttpGet("isUsernameValid/{username}")]
        public async Task<bool> IsUsernameValid([FromRoute]string username, CancellationToken ct)
        {
            return await _userService.IsUsernameValidAsync(username, ct);
        }

        [HttpPut("image")]
        [Consumes("multipart/form-data")]
        [Authorize]
        public async Task<string> UploadImage([FromForm] UploadUserImageRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            var guidUserId = GetPublicUserIdAsync();

            if (request == null || request.Image == null || request.Image.Length == 0)
            {
                throw new EntityCreationException("No image was provided.");
            }

            var allowedContentTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/webp" };

            if (!allowedContentTypes.Contains(request.Image.ContentType))
            {
                throw new EntityCreationException($"Invalid image format for '{request.Image.FileName}'. Only JPG, PNG, and WebP are allowed.");
            }

            var stream = request.Image.OpenReadStream();

            var url = await _fileStorageService.UploadImageAsync(stream, guidUserId.ToString(), UploadType.UserImage, ct);

            await _userService.UpdateImageAsync(userId, url, ct);

            return url;
        }
        #endregion
    }
}
