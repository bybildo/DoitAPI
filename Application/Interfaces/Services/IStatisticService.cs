using Application.DTOs.Statistics.Requests;
using Application.DTOs.Statistics.Response;
using Domain.Enums;

namespace Application.Interfaces.Services
{
    public interface IStatisticService
    {
        Task<(bool isSuccess, double quota, long? lessonId, bool isNewCard)> UpdateStatisticsAsync(long userId, UpdateCardStatisticsRequest request, CancellationToken ct);
        Task<StatisticsOverviewResponse> GetOverviewResponseAsync(long userId, CancellationToken ct);
        Task<StatisticsActivityResponse> GetActivityResponseAsync(long userId, StatisticsPeriodType period, CancellationToken ct);
    }
}