using Domain.Enums;
using System.Data;

namespace Domain.Entities
{
    public class CardStatistics
    {
        public long Id { get; init; }
        public Guid UserId { get; init; }
        public User User { get; init; }
        public long CardId { get; init; }
        public Card Card { get; init; }

        public DateTime FirstReview { get; init; }
        public DateTime LastReview { get; init; }
        public DateTime Due { get; init; }
        public CardProgressStatusType Status { get; init; }
        public double Stability { get; init; }
        public double Difficulty { get; init; }
        public int CorrectAnswer { get; set; }
        public int IncorrectAnswer { get; set; }
        public int Step { get; init; }

        public CardStatistics() { }

        public CardStatistics(Guid userId, long cardId)
        {
            UserId = userId;
            CardId = cardId;
            FirstReview = DateTime.UtcNow;
            LastReview = DateTime.UtcNow;
            Due = DateTime.UtcNow;
            Status = CardProgressStatusType.New;
            Stability = 0;
            Difficulty = 0;
            CorrectAnswer = 0;
            IncorrectAnswer = 0;
            Step = 0;
        }

        public void AddAnswer(bool isCorrect)
        {
            if (isCorrect)
                CorrectAnswer++;
            else
                IncorrectAnswer++;
        }
    }
}
