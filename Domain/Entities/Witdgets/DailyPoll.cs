using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Witdgets
{
    public class DailyPoll
    {
        public int Id { get; set; }

        public DateOnly? Date { get; set; }

        [Required]
        [MaxLength(300)]
        public string Question { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Dictionary<string, string> QuestionTranslations { get; set; } = new();

        public ICollection<DailyPollOption> Options { get; set; } = [];

        public ICollection<DailyPollVote> Votes { get; set; } = [];
    }
}
