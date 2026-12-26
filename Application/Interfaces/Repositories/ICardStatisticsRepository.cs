using Application.DTOs.Search.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICardStatisticsRepository
    {
        Task<CardStatistics?> GetStatisticForCardAsync(long userId, long cardId, long? termId, long? defId, CancellationToken ct);
        Task AddAsync(CardStatistics cardStatistics, CancellationToken ct);
        Task UpdateAsync(CardStatistics cardStatistics, CancellationToken ct);
        Task<Dictionary<long, CardStatistics>> GetDictionaryForCardsAsync(long userId, List<Card> cards, CancellationToken ct);
        Task<Dictionary<long, double>> GetStabilityDictionaryForCardsAsync(long userId, List<Card> cards, CancellationToken ct);
        Task<List<CardStatistics>> GetBySearchRequestAsync(long userId, SearchRequest searchRequest, CancellationToken ct);
        Task<double> CalculateProgressSumAsync(long userId, long lessonId, double targetStabilityDays, CancellationToken ct);
        Task<bool> AreAllCardsInReviewAsync(long userId, long lessonId, long? excludeCardId = null, CancellationToken ct = default);
    }
}
