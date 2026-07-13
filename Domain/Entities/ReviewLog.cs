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
        public int Progress { get; private set; }


        private ReviewLog() { }

        public ReviewLog(CardStatistics cardStatistics, Rating rating, double durationMs, int scheduledDays)
        {
            CardStatistics = cardStatistics;
            Rating = rating;
            State = cardStatistics.Status;
            DurationMs = durationMs;
            Stability = cardStatistics.Stability;
            Difficulty = cardStatistics.Difficulty;
            Progress = cardStatistics.Progress;
            ScheduledDays = scheduledDays;
            ReviewDate = DateTime.UtcNow;
            Step = cardStatistics.Step;
        }
    }
}
