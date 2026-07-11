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
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<CardStatistics> GetByCardIdAsync(Guid userId, long cardId, CancellationToken ct)
        {
            return await _dbContext.CardStatistics.FirstOrDefaultAsync(x => x.UserId == userId && x.CardId == cardId, ct);
        }

        public async Task UpdateAsync(CardStatistics cardStatistics, CancellationToken ct)
        {
            _dbContext.Update(cardStatistics);
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
