using Application.DTOs.Users.Requests;
using Application.DTOs.Users.Responses;
using Application.Interfaces.Services;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    [Route("api/auth")]
    public class UsersAuthController : BaseController
    {
        private readonly IUserAuthService _userService;

        public UsersAuthController(IUserAuthService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<ShortUserInfoResponse>> Get()
        {
            var userId = await GetUserIdAsync();
            var userIdString = userId.ToString();
            var userName = User.FindFirstValue(ClaimTypes.Name);
            var picture = User.FindFirstValue("pictureUrl");

            return Ok(new ShortUserInfoResponse(userIdString, userName ?? "", picture ?? ""));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserRequest request, CancellationToken ct)
        {
            var token = await _userService.LoginOrCreateUserAsync(request.GoogleToken, ct);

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
