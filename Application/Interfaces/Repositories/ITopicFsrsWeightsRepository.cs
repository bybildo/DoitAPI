using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ITopicFsrsWeightsRepository
    {
        Task AddAsync(TopicFsrsWeights topicFsrsWeights, CancellationToken cancellationToken);
        Task<TopicFsrsWeights?> GetByCardIdAsync(Guid userId, long cardId, CancellationToken ct);
        Task<TopicFsrsWeights?> GetByTopicIdAsync(Guid userId, int topicId, CancellationToken ct);
    }
}
