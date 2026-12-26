using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IReviewLogRepository
    {
        Task AddAsync(ReviewLog reviewLog, CancellationToken ct);
        Task<DateTime?> GetLastReviewDateAsync(long userId, CancellationToken ct);
        Task<int> GetCurrentAccuracyStreakAsync(long userId, CancellationToken ct);
    }
}
