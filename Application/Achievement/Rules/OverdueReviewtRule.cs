using Application.Interfaces.Events;
using Domain.Achievements;
using Domain.Enums;
using Domain.Events;

namespace Application.Achievement.Rules
{
    public class OverdueReviewtRule : IAchievementRule<CardProcessedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.OverdueReview;

        public Task<int?> EvaluateProgressAsync(CardProcessedEvent e, int currentProgress, CancellationToken ct)
        {
            if (e.PreviousState != CardProgressStatusType.Review || e.OverdueDays < 14)
                return Task.FromResult<int?>(null);

            return Task.FromResult<int?>(currentProgress + 1);
        }
    }
}
