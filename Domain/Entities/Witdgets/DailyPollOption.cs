using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Witdgets
{
    public class DailyPollOption
    {
        public int Id { get; set; }

        public int DailyPollId { get; set; }
        public DailyPoll DailyPoll { get; set; } = null!;

        public byte Order { get; set; }

        [Required]
        [MaxLength(150)]
        public string Text { get; set; } = null!;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public int VotesCount { get; set; }

        public Dictionary<string, string> TextTranslations { get; set; } = new();
    }
}
