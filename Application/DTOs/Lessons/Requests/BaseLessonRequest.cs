using Application.DTOs.Cards.Request;
using Domain.Constants;
using Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace Application.DTOs.Lessons.Requests
{
    public abstract record BaseLessonRequest
    {
        [Required, MaxLength(LessonConstants.MaxTitleLength)]
        public string Title { get; init; }

        [MaxLength(LessonConstants.MaxDescriptionLength)]
        public string Description { get; init; }

        [Required]
        public string Topic { get; init; }

        public PrivacyType Privacy { get; init; } = PrivacyType.Private;

        public string? FromLanguage { get; init; }
        public string? ToLanguage { get; init; }

        [Required, MaxLength(LessonConstants.MaxCardsLength)]
        public List<CardRequest> Cards { get; init; } = new();

        [MaxLength(LessonConstants.MaxTagsLength)]
        public List<string>? Tags { get; init; } = new();

        [Url]
        public string? ImageUrl { get; init; }

        [MaxLength(LessonConstants.MaxPassageLength)]
        public string? Password { get; init; }

        public List<string> AccessUsers { get; init; } = new();
    }
}
