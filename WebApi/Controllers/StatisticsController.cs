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
        public async Task<bool> UpdateCardStatistic([FromBody] UpdateCardStatisticsRequest request, CancellationToken ct) => await UpdateFsrsCardStatistic(request, ct, false);

        [HttpPatch("fsrs")]
        [Authorize]
        public async Task<bool> UpdateFsrsCardStatistic([FromBody] UpdateCardStatisticsRequest request, CancellationToken ct, bool isFsrs = true)
        {
            var userId = await GetUserIdAsync();
            var result = await _statisticService.UpdateStatisticsAsync(userId, request, ct);

            if (result.lessonId != null)
               await _lessonService.AddCurrentEnergyAsync(userId, result.lessonId.Value, result.quota, result.isNewCard, isFsrs, ct);

            return result.isSuccess;
        }
    }
}
