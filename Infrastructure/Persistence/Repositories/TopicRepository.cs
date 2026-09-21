using Application.DTOs.Search.Requests;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class TopicRepository : ITopicRepository
    {
        private readonly AppDbContext _dbContext;

        public TopicRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Topic topic, CancellationToken ct)
        {
            _dbContext.Topics.Add(topic);
        }

        public async Task<Topic?> GetByCardIdAsync(long cardId, CancellationToken ct)
        {
            return await _dbContext.Lessons
                 .Where(l => l.Cards.Any(c => c.Id == cardId))
                 .Select(l => l.Topic)
                 .FirstOrDefaultAsync(ct);
        }

        public async Task<Topic?> GetByNameAsync(string text, CancellationToken ct)
        {
            var topic = await _dbContext.Topics.FirstOrDefaultAsync(x => x.Name == text, ct);
            return topic;
        }

        public async Task<List<Topic>?> GetListByTextAsync(string text, CancellationToken ct, int limit = 1)
        {
            if (limit < 1) return null;
            if (string.IsNullOrEmpty(text)) text = "";

            var topics = await _dbContext.Topics
                .Where(x => EF.Functions.ILike(x.Name, $"%{text}%"))
                .OrderByDescending(x => EF.Functions.ILike(x.Name, text))
                .ThenBy(x => x.Id)
                .Take(limit)
                .ToListAsync(ct);

            if (topics.Count > 0 || text.Length > 0)
                return topics;

            return await _dbContext.Topics
                .OrderBy(x => x.Id)
                .Take(limit)
                .ToListAsync(ct);
        }

        public async Task<List<(Topic Topic, int UsesTotal)>> GetListByTextAsyncForSearch(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var text = searchRequest.Text.Trim();

            var query = _dbContext.Topics.Where(x => EF.Functions.ILike(x.Name, $"%{text}%"));

            if (searchRequest.InteractedOnly)
                query = query.Where(topic => topic.Lessons.Any(l =>
                    l.UserLessonSettings.Any(s => s.UserId == userId)));

            var result = query.Select(topic => new
            {
                Topic = topic,
                UsesTotal = searchRequest.InteractedOnly
                    ? topic.Lessons.Count(l => l.UserLessonSettings.Any(s => s.UserId == userId))
                    : topic.UsesTotal,
                Relevance =
                    topic.Name.ToLower() == text.ToLower() ? 0 :
                    topic.Name.ToLower().StartsWith(text.ToLower()) ? 1 : 2
            });

            result = result
                .OrderBy(x => x.Relevance)
                .ThenByDescending(x => x.UsesTotal);

            if (searchRequest.Skip > 0)
                result = result.Skip(searchRequest.Skip);

            if (searchRequest.Take > 0)
                result = result.Take(searchRequest.Take);

            var data = await result.ToListAsync(ct);

            return data.Select(x => (x.Topic, x.UsesTotal)).ToList();
        }
    }
}
