using Application.Interfaces.Events;
using Application.Interfaces.Repositories;
using Application.Utils;
using Domain.Achievements;
using Domain.Events;

namespace Application.Achievement.Rules
{
    public class WelcomeBackRule(IReviewLogRepository reviewLogRepository, IUserTimezoneContext timezoneContext) : IAchievementRule<CardProcessedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.WelcomeBack;

        public async Task<int?> EvaluateProgressAsync(CardProcessedEvent e, int currentProgress, CancellationToken ct)
        {
            var lastReviewUtc = await reviewLogRepository.GetLastReviewDateAsync(e.UserId, ct);

            if (!lastReviewUtc.HasValue)
                return null;

            var lastReviewLocalDate = TimezoneUtils.GetUserLocalDate(lastReviewUtc.Value, timezoneContext.TimezoneId);
            var todayLocalDate = TimezoneUtils.GetUserLocalDate(timezoneContext.TimezoneId);

            int daysAbsent = todayLocalDate.DayNumber - lastReviewLocalDate.DayNumber;

            if (daysAbsent < 30)
                return null;

            return currentProgress + 1;
        }
    }
}
