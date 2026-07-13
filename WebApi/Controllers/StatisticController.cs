using Application.DTOs.Statistics.Requests;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    public class StatisticController : BaseController
    {
        IStatisticService _statisticService;

        public StatisticController(IStatisticService statisticService)
        {
            _statisticService = statisticService;
        }

        [HttpPatch]
        [Authorize]
        public async Task<IActionResult> UpdateCardStatistic([FromBody] UpdateCardStatisticRequest request, CancellationToken ct)
        {
            await _statisticService.UpdateStatisticsAsync(GetUserId(), request, ct);
            return Ok();
        }
    }
}
