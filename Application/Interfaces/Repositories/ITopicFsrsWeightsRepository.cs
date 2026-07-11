using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ITopicFsrsWeightsRepository
    {
        Task<TopicFsrsWeights> GetByTopicIdAsync(Guid userId, int topicId, CancellationToken ct);
    }
}
