using Application.DTOs.Search.Requests;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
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

        #region Search
        public async Task<List<CardStatistics>> GetBySearchRequestAsync(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var text = searchRequest.Text.Trim();

            if (string.IsNullOrWhiteSpace(text))return [];

            var collocation = await FindCollocationAsync(text, ct);

            if (collocation == null)return [];

            return searchRequest.InteractedOnly
                ? await GetInteractedCardsAsync(userId, collocation.Id, searchRequest, ct)
                : await GetPopularCardsAsync(userId, collocation.Id, searchRequest, ct);
        }

        private async Task<Collocation?> FindCollocationAsync(string text, CancellationToken ct)
        {
            return await _dbContext.Collocations
                .Where(x => EF.Functions.ILike(x.Text, $"%{text}%"))
                .OrderBy(x => EF.Functions.ILike(x.Text, text) ? 0 : EF.Functions.ILike(x.Text, $"{text}%") ? 1 : 2)
                .ThenByDescending(x => x.UsesTotal)
                .FirstOrDefaultAsync(ct);
        }

        private async Task<List<CardStatistics>> GetInteractedCardsAsync(long userId, long collocationId, SearchRequest searchRequest, CancellationToken ct)
        {
            var query = _dbContext.Cards
                .Where(c => (c.TermId == collocationId || c.DefinitionId == collocationId) &&
                            c.Lesson!.UserLessonSettings.Any(uls => uls.UserId == userId))
                .OrderByDescending(c => c.Id)
                .AsQueryable();

            if (searchRequest.Skip > 0)
                query = query.Skip(searchRequest.Skip);

            if (searchRequest.Take > 0)
                query = query.Take(searchRequest.Take);

            var matchedCards = await query
                .Include(c => c.Lesson).ThenInclude(c => c.UserLessonSettings)
                .Include(c => c.Term)
                .Include(c => c.Definition)
                .ToListAsync(ct);

            if (matchedCards.Count == 0) return [];

            var cardIds = matchedCards.Select(c => c.Id).ToList();
            var termIds = matchedCards.Select(c => c.TermId).Where(id => id.HasValue).Select(id => id!.Value).ToList();
            var defIds = matchedCards.Select(c => c.DefinitionId).Where(id => id.HasValue).Select(id => id!.Value).ToList();

            var existingStatsList = await _dbContext.CardStatistics
                .AsNoTracking()
                .Where(s => s.UserId == userId &&
                    (
                        (s.CardId != null && cardIds.Contains(s.CardId.Value)) ||
                        (s.TermId != null && termIds.Contains(s.TermId.Value) && s.DefinitionId != null && defIds.Contains(s.DefinitionId.Value))
                    ))
                .ToListAsync(ct);

            return matchedCards.Select(c =>
            {
                var stat = existingStatsList.FirstOrDefault(s => s.CardId == c.Id);

                if (stat == null)
                {
                    stat = existingStatsList.FirstOrDefault(s => s.TermId == c.TermId && s.DefinitionId == c.DefinitionId);
                }

                if (stat != null)
                {
                    stat.CardId = c.Id;
                    stat.Card = c;
                    return stat;
                }

                return new CardStatistics
                {
                    UserId = userId,
                    CardId = c.Id,
                    Card = c,
                    TermId = c.TermId,
                    Term = c.Term,
                    DefinitionId = c.DefinitionId,
                    Definition = c.Definition,
                    Status = CardProgressStatusType.New,
                    Stability = 0,
                    Difficulty = 0,
                    CorrectAnswer = 0,
                    IncorrectAnswer = 0,
                    Step = 0
                };
            }).ToList();
        }

        private async Task<List<CardStatistics>> GetPopularCardsAsync(long userId, long collocationId, SearchRequest searchRequest, CancellationToken ct)
        {
            var query = _dbContext.Cards
                .Where(c => c.TermId == collocationId || c.DefinitionId == collocationId)
                .Select(c => c.TermId == collocationId ? c.DefinitionId : c.TermId)
                .Where(id => id != null)
                .GroupBy(id => id!.Value)
                .Select(g => new
                {
                    CollocationId = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.CollocationId)
                .Skip(searchRequest.Skip);

            if (searchRequest.Take > 0)
                query = query.Take(searchRequest.Take);

            var popularCollocations = await query.ToListAsync(ct);

            if (popularCollocations.Count == 0) return [];

            var popularIds = popularCollocations
                .Select(x => x.CollocationId)
                .ToList();

            var cards = await _dbContext.Cards
                .Where(c =>
                    (c.TermId == collocationId &&
                     c.DefinitionId != null && 
                     popularIds.Contains(c.DefinitionId.Value)) || (c.DefinitionId == collocationId 
                     && c.TermId != null &&
                     popularIds.Contains(c.TermId.Value)))
                .Include(c => c.Term)
                .Include(c => c.Definition)
                .ToListAsync(ct);

            var order = popularCollocations
                .Select((x, i) => new { x.CollocationId, Index = i })
                .ToDictionary(x => x.CollocationId, x => x.Index);

            return cards
                .GroupBy(c =>
                    c.TermId == collocationId ? c.DefinitionId!.Value : c.TermId!.Value)
                .Select(g => g.OrderBy(c => c.Id).First())
                .OrderBy(c =>
                {
                    var otherId = c.TermId == collocationId ? c.DefinitionId!.Value : c.TermId!.Value;
                    return order[otherId];
                })
                .Select(c => new CardStatistics
                {
                    UserId = userId,
                    CardId = c.Id,
                    Card = c,
                    TermId = c.TermId,
                    Term = c.Term,
                    DefinitionId = c.DefinitionId,
                    Definition = c.Definition,
                    Status = CardProgressStatusType.New,
                    Stability = 0,
                    Difficulty = 0,
                    CorrectAnswer = 0,
                    IncorrectAnswer = 0,
                    Step = 0
                })
                .ToList();
        }
        #endregion
    }
}