using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.External
{
    public record AiLessonGeneratorRequest
    {
        public string Topic { get; init; } = "";
        [Required]
        public string UserPrompt { get; init; } = "";
        public int CardsCount { get; init; } = 5;
    }
}
