using Domain.Achievements;

namespace Application.Achievement
{
    public record UnlockedAchievementDto(AchievementCodeType Code, int Level, bool isSecret);

    public class AchievementNotificationContext
    {
        private readonly List<UnlockedAchievementDto> _unlocked = [];
        public IReadOnlyList<UnlockedAchievementDto> Unlocked => _unlocked;

        public void Add(AchievementCodeType code, int level, bool isSecret) => _unlocked.Add(new UnlockedAchievementDto(code, level, isSecret));
    }
}
