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
            await _dbContext.SaveChangesAsync(ct);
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
    }
}
