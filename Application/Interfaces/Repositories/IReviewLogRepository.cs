using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IReviewLogRepository
    {
        Task AddAsync(ReviewLog reviewLog, CancellationToken ct);        
    }
}
