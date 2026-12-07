using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Response
{
    public record SearchShortCollectionResponse
    {
        [Required] public Guid Id { get; init; }
        [Required] public string Title { get; init; } = string.Empty;
        [Required] public int LessonCount { get; init; }
        [Required] public int CollectionCount { get; init; }
        [Required] public bool IsAdded { get; init; }
        public string? ImageUrl { get; init; }
    }
}
