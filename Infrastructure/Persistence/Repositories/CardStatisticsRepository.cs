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

        public async Task<double> CalculateProgressSumAsync(long userId, long lessonId, double targetStabilityDays, CancellationToken ct)
        {
            double progressSum = await _dbContext.Cards
                .Where(c => c.LessonId == lessonId)
                .Select(c => _dbContext.CardStatistics
                    .Where(s => s.UserId == userId &&
                                (s.CardId == c.Id ||
                                (c.TermId != null && c.DefinitionId != null && s.TermId == c.TermId && s.DefinitionId == c.DefinitionId)))
                    .Select(s => s.Stability)
                    .FirstOrDefault())
                .SumAsync(stability => (double?)(
                    (stability / targetStabilityDays) * 100 > 100 ? 100 : (stability / targetStabilityDays) * 100), ct) ?? 0;

            return progressSum;
        }

        public async Task<bool> AreAllCardsInReviewAsync(long userId, long lessonId, long? excludeCardId = null, CancellationToken ct = default)
        {
            bool hasUnreviewedCards = await _dbContext.Cards
                .Where(c => c.LessonId == lessonId && (!excludeCardId.HasValue || c.Id != excludeCardId.Value))
                .AnyAsync(c => !_dbContext.CardStatistics.Any(cs =>
                    cs.UserId == userId &&
                    cs.Status == CardProgressStatusType.Review &&
                    (
                        (c.TermId != null && c.DefinitionId != null && cs.TermId == c.TermId && cs.DefinitionId == c.DefinitionId) ||
                        (c.TermId == null || c.DefinitionId == null) && cs.CardId == c.Id
                    )
                ), ct);

            return !hasUnreviewedCards;
        }

        #region Search
        public async Task<List<CardStatistics>> GetBySearchRequestAsync(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var text = searchRequest.Text.Trim();

            if (string.IsNullOrWhiteSpace(text)) return [];

            var collocationIds = await _dbContext.Collocations
                .Where(x => EF.Functions.ILike(x.Text, $"%{text}%"))
                .OrderBy(x => EF.Functions.ILike(x.Text, text) ? 0 : EF.Functions.ILike(x.Text, $"{text}%") ? 1 : 2)
                .ThenByDescending(x => x.UsesTotal)
                .Select(x => x.Id)
                .Take(10)
                .ToListAsync(ct);

            if (collocationIds.Count == 0) return [];

            return searchRequest.InteractedOnly
                ? await GetInteractedCardsAsync(userId, collocationIds, searchRequest, ct)
                : await GetPopularCardsAsync(userId, collocationIds, searchRequest, ct);
        }

        private async Task<List<CardStatistics>> GetInteractedCardsAsync(long userId, List<long> collocationIds, SearchRequest searchRequest, CancellationToken ct)
        {
            var groupedCards = await _dbContext.Cards
                .Where(c => c.TermId != null && c.DefinitionId != null &&
                            (collocationIds.Contains(c.TermId.Value) || collocationIds.Contains(c.DefinitionId.Value)) &&
                            c.Lesson!.UserLessonSettings.Any(uls => uls.UserId == userId))
                .GroupBy(c => new { c.TermId, c.DefinitionId })
                .Select(g => new
                {
                    CardId = g.Max(c => c.Id),
                    TermId = g.Key.TermId,
                    DefinitionId = g.Key.DefinitionId
                })
                .ToListAsync(ct);

            if (groupedCards.Count == 0) return [];

            var orderDict = collocationIds
                .Select((id, index) => new { id, index })
                .ToDictionary(x => x.id, x => x.index);

            var cardIdsToFetch = groupedCards
                .OrderBy(x => Math.Min(
                    x.TermId.HasValue && orderDict.TryGetValue(x.TermId.Value, out var tIndex) ? tIndex : int.MaxValue,
                    x.DefinitionId.HasValue && orderDict.TryGetValue(x.DefinitionId.Value, out var dIndex) ? dIndex : int.MaxValue))
                .Select(x => x.CardId)
                .Skip(searchRequest.Skip)
                .Take(searchRequest.Take > 0 ? searchRequest.Take : groupedCards.Count)
                .ToList();

            if (cardIdsToFetch.Count == 0) return [];

            var matchedCards = await _dbContext.Cards
                .Where(c => cardIdsToFetch.Contains(c.Id))
                .Include(c => c.Lesson)
                .Include(c => c.Term)
                .Include(c => c.Definition)
                .ToListAsync(ct);

            var matchedCardsDict = matchedCards.ToDictionary(c => c.Id);

            matchedCards = cardIdsToFetch
                .Where(id => matchedCardsDict.ContainsKey(id))
                .Select(id => matchedCardsDict[id])
                .ToList();

            return await AttachStatisticsAsync(userId, matchedCards, ct);
        }

        private async Task<List<CardStatistics>> GetPopularCardsAsync(long userId, List<long> collocationIds, SearchRequest searchRequest, CancellationToken ct)
        {
            var groupedCards = await _dbContext.Cards
                .Where(c => c.TermId != null && c.DefinitionId != null &&
                            (collocationIds.Contains(c.TermId.Value) || collocationIds.Contains(c.DefinitionId.Value)))
                .GroupBy(c => new { c.TermId, c.DefinitionId })
                .Select(g => new
                {
                    Count = g.Count(),
                    CardId = g.Max(c => c.Id),
                    TermId = g.Key.TermId,
                    DefinitionId = g.Key.DefinitionId
                })
                .ToListAsync(ct);

            if (groupedCards.Count == 0) return [];

            var orderDict = collocationIds
                .Select((id, index) => new { id, index })
                .ToDictionary(x => x.id, x => x.index);

            var cardIdsToFetch = groupedCards
                .OrderBy(x => Math.Min(
                    x.TermId.HasValue && orderDict.TryGetValue(x.TermId.Value, out var tIndex) ? tIndex : int.MaxValue,
                    x.DefinitionId.HasValue && orderDict.TryGetValue(x.DefinitionId.Value, out var dIndex) ? dIndex : int.MaxValue))
                .ThenByDescending(x => x.Count)
                .Select(x => x.CardId)
                .Skip(searchRequest.Skip)
                .Take(searchRequest.Take > 0 ? searchRequest.Take : groupedCards.Count)
                .ToList();

            if (cardIdsToFetch.Count == 0) return [];

            var matchedCards = await _dbContext.Cards
                .Where(c => cardIdsToFetch.Contains(c.Id))
                .Include(c => c.Lesson)
                .Include(c => c.Term)
                .Include(c => c.Definition)
                .ToListAsync(ct);

            var matchedCardsDict = matchedCards.ToDictionary(c => c.Id);

            matchedCards = cardIdsToFetch
                .Where(id => matchedCardsDict.ContainsKey(id))
                .Select(id => matchedCardsDict[id])
                .ToList();

            return await AttachStatisticsAsync(userId, matchedCards, ct);
        }

        private async Task<List<CardStatistics>> AttachStatisticsAsync(long userId, List<Card> matchedCards, CancellationToken ct)
        {
            var termIds = matchedCards.Select(c => c.TermId).Where(id => id.HasValue).Select(id => id!.Value).ToList();
            var defIds = matchedCards.Select(c => c.DefinitionId).Where(id => id.HasValue).Select(id => id!.Value).ToList();

            var existingStatsList = await _dbContext.CardStatistics
                .AsNoTracking()
                .Where(s => s.UserId == userId &&
                            s.TermId != null && termIds.Contains(s.TermId.Value) &&
                            s.DefinitionId != null && defIds.Contains(s.DefinitionId.Value))
                .ToListAsync(ct);

            return matchedCards.Select(c =>
            {
                var stat = existingStatsList.FirstOrDefault(s => s.TermId == c.TermId && s.DefinitionId == c.DefinitionId);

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
                    Due = DateTime.UtcNow,
                    Stability = 0,
                    Difficulty = 0,
                    CorrectAnswer = 0,
                    IncorrectAnswer = 0,
                    Step = 0
                };
            }).ToList();
        }
        #endregion
    }
}