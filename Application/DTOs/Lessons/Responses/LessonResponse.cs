using Application.DTOs.Cards.Responses;
using Application.DTOs.Internal;
using DocumentFormat.OpenXml.Presentation;
using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Responses
{
    public record LessonResponse
    {
        [Required] public required Guid Id { get; init; }
        [Required] public required Guid AuthorId { get; init; }
        [Required] public required string Topic { get; init; }
        [Required] public required string Title { get; init; }
        [Required] public required string Description { get; init; }
        [Required] public required string AuthorName { get; init; }
        [Required] public required string? AuthorAvatar { get; init; }
        [Required] public required PrivacyType Privacy { get; init; }
        [Required] public required List<TeachingMethodsType> TeachingMethods { get; init; }
        [Required] public required DateTime CreatedAt { get; init; }
        [Required] public required List<string> Tags { get; init; }
        [Required] public required CardWithProgressResponse[] Cards { get; init; }
        [Required] public required bool IsFavorite { get; init; }
        [Required] public required bool IsAuthor { get; init; }
        public TitleGuidResponse? TitleGuidResponse { get; init; }
        public required string? FromLanguage { get; init; }
        public required string? ToLanguage { get; init; }
        public required string? LessonImageUrl { get; init; }
        public required DateTime? LastRepetitionAt { get; init; }
        public DateTime? FsrsRecommendedTime { get; init; }
        public FsrsProgressPercentDto? FsrsProgressPercent { get; init; }
        public DeadlineProgressPercentDto? DeadlineProgressPercent { get; init; }
        public DateOnly? DeadlineDate { get; init; }
        public bool IsEnergyIgnore { get; init; }
    }
}
