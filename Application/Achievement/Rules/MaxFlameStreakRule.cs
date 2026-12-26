using Application.Interfaces.Events;
using Application.Interfaces.Repositories;
using Application.Utils;
using Domain.Achievements;
using Domain.Enums;
using Domain.Events;

namespace Application.Achievement.Handlers
{
    public class MaxFlameStreakRule(IUserRepository _userRepository, IUserTimezoneContext timezoneContext) : IAchievementRule<StreakUpdatedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.MaxFlameStreak;

        public async Task<int?> EvaluateProgressAsync(StreakUpdatedEvent e, int currentProgress, CancellationToken ct)
        {
            if (e.TodayFlameStatus != FlameStatus.MaxFlame)
                return null;

            var today = TimezoneUtils.GetUserLocalDate(timezoneContext.TimezoneId);
            int previousStreak = await _userRepository.GetConsecutiveMaxFlameDaysBeforeTodayAsync(e.UserId, today, ct);
            int totalStreak = previousStreak + 1;

            return totalStreak > currentProgress ? totalStreak : null;
        }
    }
}
