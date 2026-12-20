using Application.DTOs.Statistics.Response;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IStatisticRepository
    {
        Task<StatisticsOverviewResponse> GetOverviewResponseAsync(long userId, CancellationToken ct);
        Task<StatisticsActivityResponse> GetActivityResponseAsync(long userId, StatisticsPeriodType period, CancellationToken ct);
    }
}
