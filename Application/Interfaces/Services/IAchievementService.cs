using Application.DTOs.Achievements.Responses;
using Domain.Achievements;

namespace Application.Interfaces.Services
{
    public interface IAchievementService
    {
        Task<List<UserAchievementResponse>> GetUserAchievementsAsync(long userId, bool isSecretUsed, CancellationToken ct);
        Task UnlockClientAchievementAsync(long userId, AchievementCodeType code, CancellationToken ct);
    }
}
