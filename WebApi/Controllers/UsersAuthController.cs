using Application.DTOs.User.Response;
using Application.DTOs.Users.Requests;
using Application.DTOs.Users.Responses;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [Route("api/auth")]
    public class UsersAuthController : BaseController
    {
        private readonly IUserAuthService _userAuthService;
        private readonly IUserService _userService;

        public UsersAuthController(IUserAuthService userAuthService, IUserService userService)
        {
            _userAuthService = userAuthService;
            _userService = userService;
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<EntryUserInfoResponse>> Get(CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            var shortUserInfo = await _userService.GetUserEntryInfoAsync(userId, ct);

            return Ok(shortUserInfo);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] GoogleTokenRequest request, CancellationToken ct)
        {
            var token = await _userAuthService.LoginOrCreateUserAsync(request.GoogleToken, ct);
            SetTokenCookie(token);
            return Ok();
        }


        [HttpGet("logout")]
        [Authorize]
        public async Task<IActionResult> logout(CancellationToken ct)
        {
            SetTokenCookie("");
            return Ok();
        }

        [HttpPut("email")]
        public async Task<IActionResult> UpdateEmail([FromBody] GoogleTokenRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            var token = await _userAuthService.UpdateEmailAsync(userId, request.GoogleToken, ct);
            SetTokenCookie(token);
            return Ok();
        }

        private void SetTokenCookie(string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(28)
            };

            Response.Cookies.Append("idToken", token, cookieOptions);
        }
    }
}
