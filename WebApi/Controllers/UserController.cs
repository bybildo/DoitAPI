using Application.DTOs.Users.Responses;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/user")]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("myInfo")]
        public async Task<UserInfoResponse> GetFullInfo(CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _userService.GetUserInfoAsync(userId, ct);
        }
    }
}
