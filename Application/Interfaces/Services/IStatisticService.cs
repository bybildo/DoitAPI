using Application.DTOs.Statistics.Requests;

namespace Application.Interfaces.Services
{
    public interface IStatisticService
    {
        Task<bool> UpdateStatisticsAsync(long userId, UpdateCardStatisticsRequest request, CancellationToken ct);
    }
}