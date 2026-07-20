using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class CardStatisticsRepository : ICardStatisticsRepository
    {
        private readonly AppDbContext _dbContext;

        public CardStatisticsRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(CardStatistics cardStatistics, CancellationToken ct)
        {
            _dbContext.Add(cardStatistics);
        }

        public async Task<Dictionary<long, CardStatistics>> GetDictionaryByCardsIdsAsync(Guid userId, List<long> cardsIds, CancellationToken ct)
        {
            return await _dbContext.CardStatistics
                .Where(x => x.UserId == userId && cardsIds.Contains(x.CardId))
                .ToDictionaryAsync(x => x.CardId, ct);
        }

        public async Task<CardStatistics?> GetByCardIdAsync(Guid userId, long cardId, CancellationToken ct)
        {
            return await _dbContext.CardStatistics
                .Include(x => x.Card).ThenInclude(x => x.Term)
                .Include(x => x.Card).ThenInclude(x => x.Definition)
                .FirstOrDefaultAsync(x => x.UserId == userId && x.CardId == cardId, ct);
        }

        public async Task UpdateAsync(CardStatistics cardStatistics, CancellationToken ct)
        {
            _dbContext.Update(cardStatistics);
        }
    }
}
