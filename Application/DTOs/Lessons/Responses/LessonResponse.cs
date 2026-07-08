using Application.DTOs.Cards.Responses;
using Domain.Enums;

namespace Application.DTOs.Lessons.Responses
{
    public record LessonResponse
    {
        public required Guid Id { get; init; }
        public required Guid AuthorId { get; init; }
        public required string Title { get; init; }
        public required string Description { get; init; }
        public required string AuthorName { get; init; }
        public required string AuthorAvatar { get; init; }
        public required PrivacyType Privacy { get; init; }
        public required List<TeachingMethodsType> TeachingMethods { get; init; }
        public required DateTime CreatedAt { get; init; }
        public required DateTime? LastRepetitionAt { get; init; }
        public required CardWithProgressResponse[] Cards { get; init; }
        public required int Progress { get; init; }
        public required List<string> Tags { get; init; }
    }
}
