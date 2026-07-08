using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class CardRepository : ICardRepository
    {
        private readonly AppDbContext _dbContext;

        public CardRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<long> CreateAsync(Card card, CancellationToken ct)
        {
            _dbContext.Add(card);
            await _dbContext.SaveChangesAsync(ct);
            return card.Id;
        }

        public async Task<Card?> GetByIdAsync(long id, CancellationToken ct)
        {
            return await _dbContext.Cards.FindAsync(id, ct);
        }

        public async Task<List<Card>> GetByLessonIdAsync(Guid lessonId, CancellationToken ct)
        {
            return await _dbContext.Cards.Where(x => x.LessonId == lessonId).ToListAsync(ct);
        }
    }
}
