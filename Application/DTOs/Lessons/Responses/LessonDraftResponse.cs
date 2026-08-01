using Domain.Enums;
using Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Responses
{
    public record LessonDraftResponse
    {
        [Required]
        public required Guid Id { get; init; }
        public required string? Title { get; init; }
        public required string? Description { get; init; }
        public required string? Topic { get; init; }
        public required string? FromLanguage { get; init; }
        public required string? ToLanguage { get; init; }
        public required List<DraftCard>? Cards { get; init; }
        public required PrivacyType Privacy { get; init; } = PrivacyType.Private;
        public required ICollection<string>? Tags { get; init; }
    }
}
