using Domain.Enums;

namespace Domain.Entities
{
    public class UserSettings
    {
        public long UserId { get; private set; }
        public User User { get; private set; }

        public int DefaultDailyQuota { get; private set; } = 15;

        private UserSettings() { }

        public UserSettings(long userId, int defaultDailyQuota)
        {
            UserId = userId;
            DefaultDailyQuota = defaultDailyQuota;
        }
    }
}
