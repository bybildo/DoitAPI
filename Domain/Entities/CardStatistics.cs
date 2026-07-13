using Domain.Enums;
using System.Data;

namespace Domain.Entities
{
    public class CardStatistics
    {
        public long Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public long CardId { get; set; }
        public Card Card { get; set; }

        public DateTime FirstReview { get; set; }
        public DateTime LastReview { get; set; }
        public DateTime Due { get; set; }
        public CardProgressStatusType Status { get; set; }
        public double Stability { get; set; }
        public double Difficulty { get; set; }
        public int CorrectAnswer { get; set; }
        public int IncorrectAnswer { get; set; }
        public int Step { get; set; }
        public int Progress { get; set; }

        public CardStatistics() { }

        public CardStatistics(Guid userId, long cardId)
        {
            UserId = userId;
            CardId = cardId;
            FirstReview = DateTime.UtcNow;
            LastReview = DateTime.UtcNow;
            Due = DateTime.UtcNow;
            Status = CardProgressStatusType.Learning;
            Stability = 0;
            Difficulty = 0;
            CorrectAnswer = 0;
            IncorrectAnswer = 0;
            Step = 0;
            Progress = 0;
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
