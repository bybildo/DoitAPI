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

        public Task<Topic> GetByCardIdAsync(long cardId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<int?> GetIdAsync(string text, CancellationToken ct)
        {
            var topic = await _dbContext.Topics.FirstOrDefaultAsync(x => x.Name == text, ct);
            return topic?.Id;
        }
    }
}
