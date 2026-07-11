using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICardStatisticsRepository
    {
        Task<CardStatistics> GtByCardIdAsync(Guid userId, Guid cardId, CancellationToken ct);
        Task<List<CardStatistics>> GetByCardIdsAsync(Guid userId, List<Guid> cardIds, CancellationToken ct);
    }
}
