using Domain.Achievements;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IUserAchievementRepository
    {
        Task<UserAchievement?> GetByUserAndCodeAsync(long userId, AchievementCodeType code, CancellationToken ct);
        Task AddAsync(UserAchievement achievement, CancellationToken ct);
        Task<List<UserAchievement>> GetAllByUserAsync(long userId, CancellationToken ct);
    }
}
