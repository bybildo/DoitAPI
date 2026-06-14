using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record AddLessonRequest
    {
        [Required, MaxLength(LessonConstants.MaxTitleLength)]
        public string Title { get; init; }

        [Required, MaxLength(LessonConstants.MaxDescriptionLength)]
        public string Description { get; init; }

        [Required]
        public string Topic { get; init; }

        public string? FromLanguage { get; init; }
        public string? ToLanguage { get; init; }

        [Required, MaxLength(LessonConstants.MaxCardsLength)]
        public List<CardRequest> Cards { get; init; } = new();
    }
}
