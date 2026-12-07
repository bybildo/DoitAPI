using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Responses
{
    public record AddableLessonShortListResponse
    {
        [Required] public Guid Id { get; init; }
        [Required] public string Title { get; init; } = string.Empty;
        [Required] public int CardsCount { get; init; }
        [Required] public bool IsAdded { get; init; }
        public string? ImageUrl { get; init; }
    }
}
