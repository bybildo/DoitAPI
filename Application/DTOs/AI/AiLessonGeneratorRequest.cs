using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AI
{
    public record AiLessonGeneratorRequest
    {
        [MaxLength(100)]
        public string Topic { get; init; } = "";
        [Required,MaxLength(LessonConstants.MaxGenerateLessonsLength)]
        public string UserPrompt { get; init; } = "";
        public int CardsCount { get; init; } = 5;
        [MaxLength(2)]
        public string? FromLanguage { get; init; } = "en";
        [MaxLength(2)]
        public string? ToLanguage { get; init; } = "en";
        public string? PictureUrl { get; init; } = null;
    }
}
