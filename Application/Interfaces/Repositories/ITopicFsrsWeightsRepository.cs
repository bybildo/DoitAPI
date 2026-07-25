using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ITopicFsrsWeightsRepository
    {
        Task AddAsync(TopicFsrsWeights topicFsrsWeights, CancellationToken cancellationToken);
        Task<TopicFsrsWeights?> GetByCardIdAsync(long userId, long cardId, CancellationToken ct);
        Task<TopicFsrsWeights?> GetByTopicIdAsync(long userId, int topicId, CancellationToken ct);
    }
}
