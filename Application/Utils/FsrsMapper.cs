using Domain.Entities;
using Domain.Enums;

namespace Application.Utils
{
    public static class FsrsMapper
    {
        public static FSRS.Core.Models.Card ToFsrsCard(this CardStatistics stats)
        {
            return new FSRS.Core.Models.Card
            {
                CardId = Guid.NewGuid(),
                Due = stats.Due,
                Difficulty = stats.Difficulty,
                LastReview = stats.LastReview,
                Stability = stats.Stability,
                State = (FSRS.Core.Enums.State)stats.Status,
                Step = stats.Step
            };
        }

        public static CardStatistics UpdateStatistics(this CardStatistics stats, FSRS.Core.Models.Card fsrsCard)
        {
            return new CardStatistics
            {
                // 1. Ідентифікатори та незмінні дані
                Id = stats.Id,
                CardId = stats.CardId,
                UserId = stats.UserId,
                FirstReview = stats.FirstReview,

                // 2. Нові розраховані дані
                Due = fsrsCard.Due,
                Status = (CardProgressStatusType)fsrsCard.State,
                Stability = fsrsCard.Stability ?? 0,
                Difficulty = fsrsCard.Difficulty ?? 0,
                Step = fsrsCard.Step ?? 0,
                LastReview = DateTime.UtcNow,

                // 3. Сервіс оновляє самостійно
                CorrectAnswer = stats.CorrectAnswer,
                IncorrectAnswer = stats.IncorrectAnswer
            };
        }
    }
}
