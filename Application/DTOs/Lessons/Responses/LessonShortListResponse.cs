using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Responses
{
    public record LessonsShortListResponse
    {
        [Required] public Guid Id { get; init; }
        [Required] public string Title { get; init; }
        [Required] public string Description { get; init; }
        [Required] public string Topic { get; init; }
        [Required] public int CardsCount { get; init; }
        [Required] public string? ImageUrl { get; init; }
        [Required] public bool IsHavePictures { get; init; }
        [Required] public DateTime CreatedAt { get; init; }
        public DateTime? OpenedAt { get; init; }
        public int? Progress { get; init; } = null;
    }
}
