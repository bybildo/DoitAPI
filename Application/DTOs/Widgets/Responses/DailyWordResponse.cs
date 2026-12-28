using Domain.Enums;

namespace Application.DTOs.Widgets.Responses
{
    public record DailyWordResponse
    {
        public string TargetWord { get; set; } = null!;
        public PartOfSpeechType PartOfSpeech { get; set; }
        public string? Transcription { get; set; }
        public string Example { get; set; } = null!;
        public string? AudioUrl { get; set; }

        public string Translation { get; set; } = null!;
        public string? ExampleTranslation { get; set; }
    }
}
