namespace Domain.Entities.Witdgets
{
    public class DailyPollVote
    {
        public int DailyPollId { get; set; }
        public DailyPoll DailyPoll { get; set; } = null!;
        
        public long UserId { get; set; }
        public User User { get; set; } = null!;

        public int DailyPollOptionId { get; set; }
        public DailyPollOption DailyPollOption { get; set; } = null!;

        public DateTime VotedAt { get; set; } = DateTime.UtcNow;
    }
}
