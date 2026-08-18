using Application.DTOs.Cards.Request;
using Domain.Constants;
using Domain.Enums;
using Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record AddLessonDraftRequest
    {
        public Guid? Id { get; init; }

        [Required, MaxLength(LessonConstants.MaxTitleLength)]
        public string Title { get; init; }

        [MaxLength(LessonConstants.MaxDescriptionLength)]
        public string? Description { get; init; }

        public string? Topic { get; init; }

        public string? FromLanguage { get; init; }
        public string? ToLanguage { get; init; }

        [MaxLength(LessonConstants.MaxCardsLength)]
        public List<CardRequest>? Cards { get; init; }

        public PrivacyType Privacy { get; init; } = PrivacyType.Private;

        [MaxLength(LessonConstants.MaxTagsLength)]
        public List<string>? Tags { get; init; }
    }
}
