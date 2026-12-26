using Microsoft.EntityFrameworkCore;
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
        }

        public async Task<DateTime?> GetLastReviewDateAsync(long userId, CancellationToken ct)
        {
            return await _dbContext.ReviewLogs
                .Where(r => r.CardStatistics.UserId == userId)
                .OrderByDescending(r => r.ReviewDate)
                .Select(r => (DateTime?)r.ReviewDate)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<int> GetCurrentAccuracyStreakAsync(long userId, CancellationToken ct = default)
        {
            var recentRatings = await _dbContext.ReviewLogs
                .Where(r => r.CardStatistics.UserId == userId)
                .OrderByDescending(r => r.ReviewDate)
                .Take(50)
                .Select(r => r.Rating)
                .ToListAsync(ct);

            return recentRatings.TakeWhile(rating => rating != Domain.Enums.Rating.Again).Count();
        }
    }
}
