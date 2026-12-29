using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Witdgets
{
    public class DailyWord
    {
        public int Id { get; set; }
        public DateOnly? Date { get; set; }

        [Required]
        [MaxLength(100)]
        public string TargetWord { get; set; } = null!;

        public PartOfSpeechType PartOfSpeech { get; set; }

        [MaxLength(100)]
        public string? Transcription { get; set; }

        [MaxLength(500)]
        public string? AudioUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public string Example { get; set; } = null!;

        public Dictionary<string, DailyWordTranslation> Translations { get; set; } = new();
    }

    public class DailyWordTranslation
    {
        public string Translation { get; set; } = null!;
        public string ExampleTranslation { get; set; } = null!;
    }
}