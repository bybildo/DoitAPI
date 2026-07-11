using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICardStatisticsRepository
    {
        Task<CardStatistics> GetByCardIdAsync(Guid userId, long cardId, CancellationToken ct);
        Task<List<CardStatistics>> GetByCardIdsAsync(Guid userId, List<long> cardIds, CancellationToken ct);
        Task AddAsync(CardStatistics cardStatistics, CancellationToken ct);
        Task UpdateAsync(CardStatistics cardStatistics, CancellationToken ct);
    }
}
