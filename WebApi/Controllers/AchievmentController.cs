using Application.DTOs.Achievements.Required;
using Application.DTOs.Achievements.Responses;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/achievements")]
    public class AchievmentController : BaseController
    {
        private IAchievementService _achievementService;
        public AchievmentController(IAchievementService achievementService)
        {
            _achievementService = achievementService;
        }

        [HttpGet]
        [Authorize]
        public async Task<List<UserAchievementResponse>> GetMyAchievements([FromQuery] bool isSecret, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _achievementService.GetUserAchievementsAsync(userId, isSecret, ct);
        }

        [HttpPost("unlock")]
        [Authorize]
        public async Task<IActionResult> TriggerAchievement([FromBody] UnclockAchievementRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _achievementService.UnlockClientAchievementAsync(userId, request.Code, ct);
            return Ok();
        }
    }
}
