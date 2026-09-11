using Application.DTOs.Statistics.Requests;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/statistics")]
    public class StatisticsController : BaseController
    {
        ILessonService _lessonService;
        IStatisticService _statisticService;

        public StatisticsController(IStatisticService statisticService, ILessonService lessonService)
        {
            _statisticService = statisticService;
            _lessonService = lessonService;
        }

        [HttpPatch]
        [Authorize]
        public async Task<bool> UpdateCardStatistic([FromBody] UpdateCardStatisticsRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            var result = await _statisticService.UpdateStatisticsAsync(userId, request, ct);
            return result.isSuccess;
        }

        [HttpPatch("fsrs")]
        [Authorize]
        public async Task<bool> UpdateFsrsCardStatistic([FromBody] UpdateCardStatisticsRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            var result = await _statisticService.UpdateStatisticsAsync(userId, request, ct);
            Console.WriteLine($"RESULT: isSuccess={result.isSuccess}, quota={result.quota}, lessonId={result.lessonId}");

            if (result.lessonId != null)
               await _lessonService.AddCurrentQuoteAsync(userId, result.lessonId.Value, result.quota, ct);

            return result.isSuccess;
        }
    }
}
