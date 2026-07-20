using Application.DTOs.Statistics.Requests;

namespace Application.Interfaces.Services
{
    public interface IStatisticService
    {
        Task UpdateStatisticsAsync(Guid userId, UpdateCardStatisticsRequest request, CancellationToken ct);
    }
}