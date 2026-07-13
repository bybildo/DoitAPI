using Domain.Entities;
using Domain.Enums;

namespace Application.Utils
{
    public static class FsrsMapper
    {
        public static FSRS.Core.Models.Card ToFsrsCard(this CardStatistics stats)
        {
            bool isBrandNew = stats.Stability == 0;

            return new FSRS.Core.Models.Card
            {
                CardId = Guid.NewGuid(),
                Due = stats.Due,
                Difficulty = isBrandNew ? null : stats.Difficulty,
                Stability = isBrandNew ? null : stats.Stability,
                Step = isBrandNew ? null : stats.Step,
                LastReview = isBrandNew ? null : stats.LastReview,

                State = stats.Status switch
                {
                    CardProgressStatusType.New => FSRS.Core.Enums.State.Learning,
                    CardProgressStatusType.Learning => FSRS.Core.Enums.State.Learning,
                    CardProgressStatusType.Review => FSRS.Core.Enums.State.Review,
                    CardProgressStatusType.Relearning => FSRS.Core.Enums.State.Relearning,
                    _ => FSRS.Core.Enums.State.Learning
                }
            };
        }

        public static void UpdateStatistics(this CardStatistics stats, FSRS.Core.Models.Card fsrsCard, LearningMemorizationType memorization = LearningMemorizationType.Standard)
        {
            stats.Due = fsrsCard.Due;
            stats.Stability = fsrsCard.Stability ?? 0;
            stats.Difficulty = fsrsCard.Difficulty ?? 0;
            stats.Step = fsrsCard.Step ?? 0;
            stats.LastReview = DateTime.UtcNow;

            stats.Status = fsrsCard.State switch
            {
                FSRS.Core.Enums.State.Learning => CardProgressStatusType.Learning,
                FSRS.Core.Enums.State.Review => CardProgressStatusType.Review,
                FSRS.Core.Enums.State.Relearning => CardProgressStatusType.Relearning,
                _ => CardProgressStatusType.Learning
            };

            stats.Progress = CalculateProgressValue(stats.Stability, stats.Status, memorization);
        }

        private static int CalculateProgressValue(double stability, CardProgressStatusType status, LearningMemorizationType memorization)
        {
            if (status == CardProgressStatusType.New || stability == 0)
                return 0;

            double targetStabilityDays = LearningMemorizationTypeComparer.CompareStabilityDaysValue(memorization);
            double progress = (stability / targetStabilityDays) * 100;

            return Math.Clamp((int)progress, 0, 100);
        }
    }
}
