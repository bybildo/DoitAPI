using Application.Interfaces.Events;
using Application.Interfaces.Repositories;
using Domain.Achievements;
using Domain.Events;

namespace Application.Achievement.Rules
{
    public class AccuracyStreakRule(IReviewLogRepository _reviewLogRepository) : IAchievementRule<CardProcessedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.AccuracyStreak;

        public async Task<int?> EvaluateProgressAsync(CardProcessedEvent e, int currentProgress, CancellationToken ct)
        {
            if (e.Rating == Domain.Enums.Rating.Again)
                return null;

            int previousStreak = await _reviewLogRepository.GetCurrentAccuracyStreakAsync(e.UserId, ct);
            int totalStreak = previousStreak + 1;

            return totalStreak > currentProgress ? totalStreak : null;
        }
    }
}
