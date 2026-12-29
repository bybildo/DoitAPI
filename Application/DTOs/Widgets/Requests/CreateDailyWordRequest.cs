using Domain.Entities.Witdgets;
using Domain.Enums;

namespace Application.DTOs.Widgets.Requests
{
    public record CreateDailyWordRequest
    {
        public DateOnly? Date { get; set; }
        public string TargetWord { get; set; } = null!;
        public PartOfSpeechType PartOfSpeech { get; set; }
        public string? Transcription { get; set; }
        public string Example { get; set; } = null!;
        public string? AudioUrl { get; set; }
        public Dictionary<string, DailyWordTranslation> Translations { get; set; } = new();
    }
}
