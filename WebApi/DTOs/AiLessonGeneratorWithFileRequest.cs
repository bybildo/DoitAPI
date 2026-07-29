using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs
{
    public class AiLessonGeneratorWithFileRequest
    {
        [MaxLength(100)]
        public string Topic { get; set; } = "";

        [MaxLength(LessonConstants.MaxGenerateLessonsLength)]
        public string? UserPrompt { get; set; } = "";

        public int CardsCount { get; set; } = 5;

        [MaxLength(2)]
        public string? FromLanguage { get; set; } = "en";

        [MaxLength(2)]
        public string? ToLanguage { get; set; } = "en";

        [Required]
        public IFormFile File { get; set; } = null!;
    }
}
