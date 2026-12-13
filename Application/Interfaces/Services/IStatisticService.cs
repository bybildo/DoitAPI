using Application.DTOs.Statistics.Requests;

namespace Application.Interfaces.Services
{
    public interface IStatisticService
    {
        Task<(bool isSuccess, double quota, long? lessonId, bool isNewCard)> UpdateStatisticsAsync(long userId, UpdateCardStatisticsRequest request, CancellationToken ct);
    }
}