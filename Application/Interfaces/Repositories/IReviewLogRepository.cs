using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IReviewLogRepository
    {
        Task AddReviewLogAsync(Guid userId, Guid cardStatisticsId, ReviewLog reviewLog, CancellationToken ct);
        Task AddReviewLogsAsync(Guid userId, Dictionary<Guid, ReviewLog> reviewLogs, CancellationToken ct);
        
    }
}
