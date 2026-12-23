using Application.DTOs.Achievements.Responses;

namespace Application.Interfaces.Services
{
    public interface IAchievementService
    {
        Task<List<UserAchievementResponse>> GetUserAchievementsAsync(long userId, bool isSecretUsed, CancellationToken ct);
    }
}
