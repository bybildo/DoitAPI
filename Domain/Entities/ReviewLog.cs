using Domain.Enums;

namespace Domain.Entities
{
    public class ReviewLog
    {
        public long Id { get; private set; }
        public long CardStatisticsId { get; private set; }
        public CardStatistics CardStatistics { get; private set; }

        public Rating Rating { get; private set; }
        public CardProgressStatusType State { get; private set; }
        public DateTime ReviewDate { get; private set; }
        public double DurationMs { get; private set; }

        public double Stability { get; private set; }
        public double Difficulty { get; private set; }
        public int ScheduledDays { get; private set; }
        public int Step { get; private set; }

        private ReviewLog() { }

        public ReviewLog(long cardStatisticsId, Rating rating, CardProgressStatusType state, double durationMs, double stability, double difficulty, int scheduledDays, int step    )
        {
            CardStatisticsId = cardStatisticsId;
            Rating = rating;
            State = state;
            DurationMs = durationMs;
            Stability = stability;
            Difficulty = difficulty;
            ScheduledDays = scheduledDays;
            ReviewDate = DateTime.UtcNow;
            Step = step;
        }
    }
}
