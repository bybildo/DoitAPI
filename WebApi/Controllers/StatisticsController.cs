using Application.DTOs.Statistics.Requests;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/statistics")]
    public class StatisticsController : BaseController
    {
        IStatisticService _statisticService;

        public StatisticsController(IStatisticService statisticService)
        {
            _statisticService = statisticService;
        }

        [HttpPatch]
        [Authorize]
        public async Task<bool> UpdateCardStatistic([FromBody] UpdateCardStatisticsRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            bool isCorrect = await _statisticService.UpdateStatisticsAsync(userId, request, ct);
            return isCorrect;
        }
    }
}
