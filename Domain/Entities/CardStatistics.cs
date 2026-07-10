using Domain.Enums;
using System.Data;

namespace Domain.Entities
{
    public class CardStatistics
    {
        public long Id { get; private set; }
        public Guid UserId { get; private set; }
        public User User { get; private set; }
        public long CardId { get; private set; }
        public Card Card { get; private set; }

        public DateTime FirstReview { get; private set; }
        public DateTime LastReview { get; private set; }
        public DateTime Due { get; private set; }
        public CardProgressStatusType  Status { get; private set; }
        public double Stability { get; private set; }
        public double Difficulty { get; private set; }
        public int Reps { get; private set; }
        public int Lapses { get; private set; }


        private CardStatistics() { }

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
            Reps = 0;
            Lapses = 0;
        }
    }
}
