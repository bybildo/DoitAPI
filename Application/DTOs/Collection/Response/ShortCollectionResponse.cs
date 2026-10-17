using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Response
{
    public class ShortCollectionResponse
    {
        [Required]
        public Guid Id { get; init; }
        [Required]
        public string Title { get; init; }
        [Required]
        public int LessonCount { get; init; }
        [Required]
        public int CollectionCount { get; init; }
        [Required]
        public DateTime UpdatedAt { get; init; }
        
        public DateTime? OpenedAt { get; init; }
        public bool? IsAdded { get; init; }
        public string? ImageUrl { get; init; }
        public int? Progress { get; init; }
    }
}
