using Application.DTOs.Search.Requests;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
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

        public async Task<Card?> GetByIdWithLessonAsync(long userId, long id, CancellationToken ct)
        {
            return await _dbContext.Cards
                .Include(x => x.Term)
                .Include(x => x.Definition)
                .Include(x => x.Lesson).ThenInclude(x => x.UserLessonSettings.Where(x => x.UserId == userId))
                .Include(x => x.Lesson).ThenInclude(x => x.UserLessonAccess.Where(x => x.UserId == userId))
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<List<Card>> GetByLessonIdAsync(long lessonId, CancellationToken ct)
        {
            return await _dbContext.Cards.Where(x => x.LessonId == lessonId).OrderBy(x => x.Index).ToListAsync(ct);
        }

        public async Task<List<(Tag Tag, int UsesTotal)>> GetListByTextAsyncForSearch(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var text = searchRequest.Text.Trim();

            var query = _dbContext.Tags
                .Where(x => EF.Functions.ILike(x.Text, $"%{text}%"));

            var result = query.Select(tag => new
            {
                Tag = tag,
                UsesTotal = searchRequest.InteractedOnly
                    ? tag.LessonTags.Count(lt =>
                        lt.Lesson.UserLessonSettings.Any(s => s.UserId == userId))
                    : tag.UsesTotal,
                Relevance =
                    tag.Text.ToLower() == text.ToLower() ? 0 :
                    tag.Text.ToLower().StartsWith(text.ToLower()) ? 1 : 2
            });

            result = result
                .OrderBy(x => x.Relevance)
                .ThenByDescending(x => x.UsesTotal);

            if (searchRequest.Skip > 0)
                result = result.Skip(searchRequest.Skip);

            if (searchRequest.Take > 0)
                result = result.Take(searchRequest.Take);

            var data = await result.ToListAsync(ct);

            return data.Select(x => (x.Tag, x.UsesTotal)).ToList();
        }

        public async Task DeleteListAsync(List<Card> cards, CancellationToken ct)
        {
            _dbContext.Cards.RemoveRange(cards);
        }

        public async Task<int> GetCountByLessonPublicIdAsync(Guid publicLessonId, CancellationToken ct)
        {
            return await _dbContext.Cards.Where(x => x.Lesson.PublicId == publicLessonId).CountAsync(ct);
        }
    }
}
