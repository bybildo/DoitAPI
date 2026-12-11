using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Request
{
    public record CardRequest

    {
        [MaxLength(LessonConstants.MaxLetterInCardLength)]
        public string? Term { get; init; }

        [MaxLength(LessonConstants.MaxLetterInCardLength)]
        public string? Definition { get; init; }

        [Url]
        public string? TermImageUrl { get; init; } = null;

        [Url]
        public string? DefinitionImageUrl { get; init; } = null;

        public bool SkipTermAudio { get; set; }
        public bool SkipDefinitionAudio { get; set; }
    }
}
