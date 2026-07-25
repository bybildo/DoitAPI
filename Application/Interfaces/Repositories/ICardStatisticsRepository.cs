using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICardStatisticsRepository
    {
        Task<CardStatistics?> GetByCardIdAsync(long userId, long cardId, CancellationToken ct);
        Task AddAsync(CardStatistics cardStatistics, CancellationToken ct);
        Task UpdateAsync(CardStatistics cardStatistics, CancellationToken ct);
        Task<Dictionary<long, CardStatistics>> GetDictionaryByCardsIdsAsync(long userId, List<long> cardsIds, CancellationToken ct);
        Task<Dictionary<long, double>> GetStabilityDictionaryByCardsIdsAsync(long userId, List<long> cardIds, CancellationToken ct);
    }
}
