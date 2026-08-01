using Domain.Enums;
using Domain.ValueObjects;

namespace Application.DTOs.Lessons.Requests
{
    public record AddLessonDraftRequest
    {
        public Guid? Id { get; init; }
        public string? Title { get; init; }
        public string? Description { get; init; }
        public string? Topic { get; init; }
        public string? FromLanguage { get; init; }
        public string? ToLanguage { get; init; }
        public List<DraftCard>? Cards { get; init; }
        public PrivacyType Privacy { get; init; } = PrivacyType.Private;
        public List<string>? Tags { get; init; }
    }
}
