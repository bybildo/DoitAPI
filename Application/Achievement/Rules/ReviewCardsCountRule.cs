using Application.Interfaces.Events;
using Domain.Achievements;
using Domain.Enums;
using Domain.Events;

namespace Application.Achievement.Rules
{
    public class ReviewCardsCountRule : IAchievementRule<CardProcessedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.ReviewCardsCount;

        public Task<int?> EvaluateProgressAsync(CardProcessedEvent e, int currentProgress, CancellationToken ct)
        {
            if (e.PreviousState != CardProgressStatusType.Review && e.CurrentState == CardProgressStatusType.Review)
            {
                return Task.FromResult<int?>(currentProgress + 1);
            }

            return Task.FromResult<int?>(null);
        }
    }
}
