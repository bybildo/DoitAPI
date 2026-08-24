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

        public async Task UpdateAsync(CardStatistics cardStatistics, CancellationToken ct)
        {
            _dbContext.Update(cardStatistics);
        }

        public async Task<CardStatistics?> GetStatisticForCardAsync(long userId, long cardId, long? termId, long? defId, CancellationToken ct)
        {
            if (termId.HasValue && defId.HasValue)
            {
                long minId = Math.Min(termId.Value, defId.Value);
                long maxId = Math.Max(termId.Value, defId.Value);

                return await _dbContext.CardStatistics
                    .Include(x => x.Term)
                    .Include(x => x.Definition)
                    .FirstOrDefaultAsync(c => c.UserId == userId
                                           && c.TermId == minId
                                           && c.DefinitionId == maxId, ct);
            }

            return await _dbContext.CardStatistics
                .Include(x => x.Card)
                .FirstOrDefaultAsync(c => c.UserId == userId
                                       && c.CardId == cardId, ct);
        }

        public async Task<Dictionary<long, CardStatistics>> GetDictionaryForCardsAsync(long userId, List<Card> cards, CancellationToken ct)
        {
            var globalCards = cards.Where(c => c.TermId != null && c.DefinitionId != null).ToList();
            var localCardIds = cards.Where(c => c.TermId == null || c.DefinitionId == null).Select(c => c.Id).ToList();

            var allTextIds = globalCards
                .SelectMany(c => new[] { c.TermId!.Value, c.DefinitionId!.Value })
                .Distinct()
                .ToList();

            var progressRecords = await _dbContext.CardStatistics
                .Where(p => p.UserId == userId &&
                    (
                        (p.CardId != null && localCardIds.Contains(p.CardId.Value))
                        ||
                        (p.TermId != null && p.DefinitionId != null
                         && allTextIds.Contains(p.TermId.Value)
                         && allTextIds.Contains(p.DefinitionId.Value))
                    ))
                .ToListAsync(ct);

            var result = new Dictionary<long, CardStatistics>();

            foreach (var card in cards)
            {
                CardStatistics? stat;

                if (card.TermId.HasValue && card.DefinitionId.HasValue)
                {
                    long minId = Math.Min(card.TermId.Value, card.DefinitionId.Value);
                    long maxId = Math.Max(card.TermId.Value, card.DefinitionId.Value);

                    stat = progressRecords.FirstOrDefault(p => p.TermId == minId && p.DefinitionId == maxId);
                }
                else
                {
                    stat = progressRecords.FirstOrDefault(p => p.CardId == card.Id);
                }

                if (stat != null)
                    result[card.Id] = stat;
            }

            return result;
        }

        public async Task<Dictionary<long, double>> GetStabilityDictionaryForCardsAsync(long userId, List<Card> cards, CancellationToken ct)
        {
            var statsDictionary = await GetDictionaryForCardsAsync(userId, cards, ct);

            return statsDictionary.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Stability);
        }
    }
}