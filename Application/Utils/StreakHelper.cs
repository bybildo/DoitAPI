using Application.DTOs.User.Response;
using Domain.Entities;
using Domain.Enums;

namespace Application.Utils
{
    public static class StreakHelper
    {
        private const double SparkMinEnergy = 0.5;
        private const double FlameMinEnergy = 10;
        private const double MaxFlameMinEnergy = 20;

        private const int MaxFreezes = 2;
        private const int DaysPerFreeze = 7;

        public static List<UserActivity> UpdateStreakAndFlame(UserSettings settings, UserActivity activity, DateOnly today)
        {
            var frozenActivities = new List<UserActivity>();
            double totalEnergyToday = activity.EnergySpent;

            var newStatus = totalEnergyToday switch
            {
                >= MaxFlameMinEnergy => FlameStatus.MaxFlame,
                >= FlameMinEnergy => FlameStatus.Flame,
                >= SparkMinEnergy => FlameStatus.Spark,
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

                    if (settings.CurrentStreak == 0)
                    {
                        settings.StartStreakDate = today;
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
                settings.StartStreakDate = null;
            }

            return frozenActivities;
        }

        public static FlameToolbarResponse BuildToolbarResponse(UserSettings? settings, ICollection<UserActivity> weekActivities, DateOnly today)
        {
            var activityMap = weekActivities.ToDictionary(a => a.Date, a => a.FlameStatus);

            int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
            var monday = today.AddDays(-daysSinceMonday);

            int daysCount = daysSinceMonday + 1;
            var weekStatuses = new List<FlameStatus>(daysCount);

            for (int i = 0; i < daysCount; i++)
            {
                var date = monday.AddDays(i);
                weekStatuses.Add(activityMap.GetValueOrDefault(date, FlameStatus.None));
            }

            int currentStreak = settings?.CurrentStreak ?? 0;
            int currentFreezes = settings?.StreakFreezes ?? 0;

            int daysToFreeze = currentFreezes >= MaxFreezes ? 0 : DaysPerFreeze - (currentStreak % DaysPerFreeze);

            return new FlameToolbarResponse
            {
                SparkMinEnergy = SparkMinEnergy,
                FlameMinEnergy = FlameMinEnergy,
                MaxFlameMinEnergy = MaxFlameMinEnergy,
                WeekStatuses = weekStatuses,
                CurrentFreezes = currentFreezes,
                MaxFreezes = MaxFreezes,
                DaysToFreeze = daysToFreeze
            };
        }

        public static FlameProfileResponse BuildProfileResponse(UserSettings? settings, Dictionary<FlameStatus, int> flameCounts, Dictionary<DateOnly, 
            FlameStatus> monthStatuses, DateOnly today, bool includeCalendar = true)
        {
            var currentStatus = monthStatuses.GetValueOrDefault(today, FlameStatus.None);

            return new FlameProfileResponse
            {
                CurrentStatusType = currentStatus,
                CurrentStreakCount = settings?.CurrentStreak ?? 0,
                SparkCount = flameCounts.GetValueOrDefault(FlameStatus.Spark, 0),
                FlameCount = flameCounts.GetValueOrDefault(FlameStatus.Flame, 0),
                MaxFlameCount = flameCounts.GetValueOrDefault(FlameStatus.MaxFlame, 0),
                CalendarStatuses = includeCalendar ? BuildCalendarResponse(monthStatuses) : null
            };
        }

        public static List<CalendarFlameStatusResponse> BuildCalendarResponse(Dictionary<DateOnly, FlameStatus> monthStatuses)
        {
            return monthStatuses
                .OrderBy(kv => kv.Key)
                .Select(kv => new CalendarFlameStatusResponse
                {
                    Date = kv.Key,
                    FlameStatus = kv.Value
                })
                .ToList();
        }
    }
}
