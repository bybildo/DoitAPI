using Domain.Achievements;

namespace Domain.Entities
{
    public class UserAchievement
    {
        public long UserId { get; set; }
        public User User { get; set; } = null!;

        public AchievementCodeType Code { get; set; }

        public int CurrentProgress { get; set; }
        public int UnlockedLevel { get; set; }

        public DateTime? LastUnlockedAt { get; set; }
    }
}
