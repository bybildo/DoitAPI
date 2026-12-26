using Application.Utils;

namespace Domain.Entities
{
    public class UserSettings
    {
        public long UserId { get; private set; }
        public User User { get; private set; }

        public bool IsShowTimeNextSession { get; set; } = true;
        public DateTime? LastFsrsStudiedAt { get; set; }

        public bool IsEnergyIgnoredAlways { get; set; }
        public bool IsEnergyIgnoredToday { get; set; }
        public bool IsEnergyIgnored => IsEnergyIgnoredAlways || IsEnergyIgnoredToday;

        public double DailyEnergy { get; set; } = 15;
        public double CurrentEnergy { get; set; } = 0;
        public DateOnly? EnergyUpdatedAt { get; set; }

        public int CurrentStreak { get; set; }
        public byte StreakFreezes { get; set; }
        public DateOnly? StartStreakDate { get; set; }
        public DateOnly? LastStreakDate { get; set; }

        private UserSettings() { }

        public UserSettings(long userId, double defaultDailyQuota)
        {
            UserId = userId;
            DailyEnergy = defaultDailyQuota;
        }

        public void ResetDailyEnergyIfNeeded(DateOnly today)
        {
            if (EnergyUpdatedAt == today) return;

            CurrentEnergy = 0;
            IsEnergyIgnoredToday = false;
            EnergyUpdatedAt = today;
        }

        public double GetActualCurrentEnergy(DateOnly today) => EnergyUpdatedAt == today ? CurrentEnergy : 0;

        public bool IsNewFsrsSession(DateTime now, TimeSpan sessionTimeout) => LastFsrsStudiedAt == null || (now - LastFsrsStudiedAt.Value) >= sessionTimeout;

        public DateTime? GetRecommendedNextSessionTime(DateTime utcNow, string? timezoneId = null)
        {
            if (!IsShowTimeNextSession || LastFsrsStudiedAt == null)
                return null;

            var today = TimezoneUtils.GetUserLocalDate(utcNow, timezoneId);
            double effectiveCurrentEnergy = EnergyUpdatedAt == today ? CurrentEnergy : 0;

            if (!IsEnergyIgnored && effectiveCurrentEnergy >= DailyEnergy)
            {
                return TimezoneUtils.GetNextMidnightUtc(utcNow, timezoneId);
            }

            TimeSpan restInterval = DailyEnergy switch
            {
                >= 60 => TimeSpan.FromHours(1.5),
                >= 30 => TimeSpan.FromHours(3),
                _ => TimeSpan.FromHours(4)
            };

            var recommendedTime = LastFsrsStudiedAt.Value.Add(restInterval);

            return recommendedTime > utcNow ? recommendedTime : null;
        }
    }
}
