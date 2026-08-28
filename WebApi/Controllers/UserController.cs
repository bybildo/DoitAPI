using Application.DTOs.External.FileStorage;
using Application.DTOs.User.Request;
using Application.DTOs.Users.Responses;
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
        public async Task<UserInfoResponse> GetFullInfo(CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _userService.GetUserInfoAsync(userId, ct);
        }

        [HttpPut("name")]
        public async Task<IActionResult> UpdateName([FromBody] UpdateNameRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _userService.UpdateNameAsync(userId, request, ct);
            return Ok();
        }

        [HttpPut("username")]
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
    }
}
