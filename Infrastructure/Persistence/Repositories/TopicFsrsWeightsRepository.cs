using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class TopicFsrsWeightsRepository : ITopicFsrsWeightsRepository
    {
        private readonly AppDbContext _dbContext;

        public TopicFsrsWeightsRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(TopicFsrsWeights topicFsrsWeights, CancellationToken cancellationToken)
        {
            _dbContext.Add(topicFsrsWeights);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<TopicFsrsWeights?> GetByCardIdAsync(Guid userId, long cardId, CancellationToken ct)
        {
            return await _dbContext.TopicFsrsWeights
                .FirstOrDefaultAsync(w => w.UserId == userId && w.TopicId == _dbContext.Lessons
                .Where(l => l.Cards.Any(c => c.Id == cardId))
                .Select(l => l.TopicId)
                .FirstOrDefault(), ct);
        }

        public async Task<TopicFsrsWeights?> GetByTopicIdAsync(Guid userId, int topicId, CancellationToken ct)
        {
           return await _dbContext.TopicFsrsWeights.FirstOrDefaultAsync(el => el.TopicId == topicId && el.UserId == userId);
        }
    }
}
