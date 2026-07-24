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

        public async Task AddAsync(string text, CancellationToken ct)
        {
            var topic = new Topic(text);
            _dbContext.Topics.Add(topic);
        }

        public async Task<Topic?> GetByCardIdAsync(long cardId, CancellationToken ct)
        {
           return await _dbContext.Lessons
                .Where(l => l.Cards.Any(c => c.Id == cardId))
                .Select(l => l.Topic)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<int?> GetIdAsync(string text, CancellationToken ct)
        {
            var topic = await _dbContext.Topics.FirstOrDefaultAsync(x => x.Name == text, ct);
            return topic?.Id;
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
    }
}
