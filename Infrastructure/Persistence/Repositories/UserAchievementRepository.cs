using Application.Interfaces.Repositories;
using Domain.Achievements;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UserAchievementRepository : IUserAchievementRepository
    {
        public readonly AppDbContext _dbContext;

        public UserAchievementRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<UserAchievement?> GetByUserAndCodeAsync(long userId, AchievementCodeType code, CancellationToken ct)
        {
            return _dbContext.UserAchievements
                .FirstOrDefaultAsync(x => x.UserId == userId && x.Code == code, ct);
        }

        public async Task AddAsync(UserAchievement achievement, CancellationToken ct)
        {
            await _dbContext.UserAchievements.AddAsync(achievement, ct);
        }

        public Task<List<UserAchievement>> GetAllByUserAsync(long userId, CancellationToken ct)
        {
            return _dbContext.UserAchievements
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .ToListAsync(ct);
        }
    }
}
