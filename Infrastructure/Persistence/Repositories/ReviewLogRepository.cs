using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Persistence.Repositories
{
    public class ReviewLogRepository : IReviewLogRepository
    {
        private readonly AppDbContext _dbContext;

        public ReviewLogRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(ReviewLog reviewLog, CancellationToken ct)
        {
            _dbContext.Add(reviewLog);
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
