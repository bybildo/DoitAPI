using Application.DTOs.Widgets.Requests;
using Application.DTOs.Widgets.Responses;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/widgets")]
    public class WidgetController : BaseController
    {
        private readonly IWidgetService _widgetService;

        public WidgetController(IWidgetService widgetService)
        {
            _widgetService = widgetService;
        }

        #region DailyWord
        // дозволити тільки для адміна в майбутньому
        [HttpPost("daily-words/generate")]
        [Authorize]
        public async Task<IActionResult> GenerateDailyWords([FromQuery] int count = 7, [FromQuery] string targetLanguageCode = "en", CancellationToken ct = default)
        {
            if (count is < 1 or > 30)
            {
                return BadRequest("Count must be between 1 and 30.");
            }

            var generatedWords = await _widgetService.GenerateDailyWordsBatchAsync(count, targetLanguageCode, ct);
            await _widgetService.AddDailyWordsRangeAsync(generatedWords, ct);

            return Ok(generatedWords);
        }

        [HttpGet("daily-word")]
        public async Task<IActionResult> GetTodayDailyWord([FromQuery] string lang = "en", CancellationToken ct = default)
        {
            await _widgetService.GetDailyWordAsync(lang, ct: ct);
            return Ok();
        }
        #endregion

        #region DailyPoll
        // дозволити тільки для адміна в майбутньому
        [HttpPost("daily-polls")]
        [Authorize]
        public async Task<IActionResult> CreateDailyPoll([FromBody] CreateDailyPollRequest request, CancellationToken ct)
        {
            await _widgetService.AddDailyPollAsync(request, ct);
            return Ok();
        }

        // дозволити тільки для адміна в майбутньому
        [HttpPost("daily-polls/list")]
        [Authorize]
        public async Task<IActionResult> CreateDailyPollsBatch([FromBody] List<CreateDailyPollRequest> requests, CancellationToken ct)
        {
            if (requests == null || requests.Count == 0)
                return BadRequest("Polls list cannot be empty.");

            await _widgetService.AddDailyPollsRangeAsync(requests, ct);
            return Ok();
        }

        [HttpGet("daily-poll")]
        public async Task<DailyPollResponse?> GetTodayDailyPoll([FromQuery] string lang = "en", CancellationToken ct = default)
        {
            var userId = await GetUserIdAsync(true, ct);
            return await _widgetService.GetDailyPollAsync(userId, lang, date: null, ct);
        }

        [HttpPost("daily-poll/vote")]
        [Authorize]
        public async Task<DailyPollResponse> VoteDailyPoll([FromBody] VoteDailyPollRequest request, [FromQuery] string lang = "en", CancellationToken ct = default)
        {
            var userId = await GetUserIdAsync();
            return await _widgetService.VoteDailyPollAsync(userId, request.OptionOrder, lang, ct);
        }

        #endregion
    }
}
