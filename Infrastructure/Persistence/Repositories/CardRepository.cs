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

        public async Task CreateAsync(Card card, CancellationToken ct)
        {
            _dbContext.Add(card);
        }

        public async Task<Card?> GetByIdAsync(long id, CancellationToken ct)
        {
            return await _dbContext.Cards
                .Include(x => x.Term)
                .Include(x => x.Definition)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<List<Card>> GetByLessonIdAsync(long lessonId, CancellationToken ct)
        {
            return await _dbContext.Cards.Where(x => x.LessonId == lessonId).OrderBy(x => x.Index).ToListAsync(ct);
        }

        public async Task DeleteListAsync(List<Card> cards, CancellationToken ct)
        {
            _dbContext.Cards.RemoveRange(cards);
        }
    }
}
