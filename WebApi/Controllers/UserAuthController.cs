using Application.DTOs.Users.Responses;
using Application.Interfaces.Services;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [Route("api/auth")]
    public class UserAuthController : ControllerBase
    {
        private readonly IUserAuthService _userService;

        public UserAuthController(IUserAuthService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        [Authorize]
        public ActionResult<ShortUserInfoResponse> Get()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(userIdString))
                throw new InternalServerException("JWT token error: The token does not contain a user ID");

            return Ok(new ShortUserInfoResponse(Guid.Parse(userIdString), userName ?? ""));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] string googleToken, CancellationToken ct)
        {
            var token = await _userService.LoginOrCreateUserAsync(googleToken, ct);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(28)
            };

            Response.Cookies.Append("idToken", token, cookieOptions);

            return Ok();
        }
    }
}
