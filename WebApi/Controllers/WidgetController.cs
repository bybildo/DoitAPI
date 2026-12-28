using Application.DTOs.Widgets.Responses;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<ActionResult<DailyWordResponse>> GetTodayDailyWord([FromQuery] string lang = "en", CancellationToken ct = default)
        {
            var word = await _widgetService.GetDailyWordAsync(lang, ct: ct);

            if (word == null)
                return NotFound("No daily words available.");

            return Ok(word);
        }
    }
}
