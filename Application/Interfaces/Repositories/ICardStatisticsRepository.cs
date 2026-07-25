using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICardStatisticsRepository
    {
        Task<CardStatistics?> GetByCardIdAsync(Guid userId, long cardId, CancellationToken ct);
        Task AddAsync(CardStatistics cardStatistics, CancellationToken ct);
        Task UpdateAsync(CardStatistics cardStatistics, CancellationToken ct);
        Task<Dictionary<long, CardStatistics>> GetDictionaryByCardsIdsAsync(Guid userId, List<long> cardsIds, CancellationToken ct);
        Task<Dictionary<long, double>> GetStabilityDictionaryByCardsIdsAsync(Guid userId, List<long> cardIds, CancellationToken ct);
    }
}
