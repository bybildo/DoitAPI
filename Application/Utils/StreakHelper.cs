using Domain.Entities;
using Domain.Enums;

namespace Application.Utils
{
    public static class StreakHelper
    {
        private const int MaxFreezes = 2;
        private const int DaysPerFreeze = 7;

        public static List<UserActivity> UpdateStreakAndFlame(UserSettings settings, UserActivity activity, DateOnly today)
        {
            var frozenActivities = new List<UserActivity>();
            int totalCardsToday = activity.NewCardsCount + activity.ReviewedCardsCount;

            var newStatus = totalCardsToday switch
            {
                >= 20 => FlameStatus.MaxFlame,
                >= 10 => FlameStatus.Flame,
                >= 1 => FlameStatus.Spark,
                _ => FlameStatus.None
            };

            if (activity.FlameStatus == FlameStatus.None && newStatus >= FlameStatus.Spark)
            {
                if (settings.LastStreakDate != today)
                {
                    if (settings.LastStreakDate != null && settings.CurrentStreak > 0 && settings.LastStreakDate < today.AddDays(-1))
                    {
                        frozenActivities = ProcessMissedDays(settings, today);
                    }

                    settings.CurrentStreak++;
                    settings.LastStreakDate = today;

                    if (settings.CurrentStreak % DaysPerFreeze == 0 && settings.StreakFreezes < MaxFreezes)
                    {
                        settings.StreakFreezes++;
                    }
                }
            }

            activity.FlameStatus = newStatus;
            return frozenActivities;
        }

        public record StreakEntryResult(bool IsChanged, List<UserActivity> FrozenActivities, int CurrentStreak, byte StreakFreezes, FlameStatus TodayFlameStatus, bool WasYesterdayFrozen);

        public static StreakEntryResult ValidateAndGetEntryState(UserSettings? settings, ICollection<UserActivity> recentActivities, DateOnly today)
        {
            var yesterday = today.AddDays(-1);
            var frozenActivities = new List<UserActivity>();
            bool isChanged = false;

            if (settings != null && settings.LastStreakDate != null && settings.CurrentStreak > 0 && settings.LastStreakDate < yesterday)
            {
                frozenActivities = ProcessMissedDays(settings, today);
                isChanged = true;
            }

            var todayFlameStatus = recentActivities
                .FirstOrDefault(a => a.Date == today)?.FlameStatus ?? FlameStatus.None;

            bool wasYesterdayFrozen =
                frozenActivities.Any(a => a.Date == yesterday && a.FlameStatus == FlameStatus.Frozen) ||
                recentActivities.Any(a => a.Date == yesterday && a.FlameStatus == FlameStatus.Frozen);

            return new StreakEntryResult(
                IsChanged: isChanged,
                FrozenActivities: frozenActivities,
                CurrentStreak: settings?.CurrentStreak ?? 0,
                StreakFreezes: settings?.StreakFreezes ?? 0,
                TodayFlameStatus: todayFlameStatus,
                WasYesterdayFrozen: wasYesterdayFrozen
            );
        }

        private static List<UserActivity> ProcessMissedDays(UserSettings settings, DateOnly today)
        {
            var frozenActivities = new List<UserActivity>();

            int missedDays = today.DayNumber - settings.LastStreakDate!.Value.DayNumber - 1;
            int freezesToUse = Math.Min(missedDays, settings.StreakFreezes);

            for (int i = 1; i <= freezesToUse; i++)
            {
                var frozenDate = settings.LastStreakDate.Value.AddDays(i);
                frozenActivities.Add(new UserActivity(settings.UserId, frozenDate)
                {
                    FlameStatus = FlameStatus.Frozen
                });
            }

            settings.StreakFreezes -= (byte)freezesToUse;

            if (freezesToUse == missedDays)
            {
                settings.LastStreakDate = today.AddDays(-1);
            }
            else
            {
                settings.CurrentStreak = 0;
            }

            return frozenActivities;
        }
    }
}
