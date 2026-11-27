using Application.DTOs.Internal;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Response
{
    public class ShortCollectionResponse
    {
        [Required]
        public Guid Id { get; init; }
        [Required]
        public string Title { get; init; } = string.Empty;
        public string? ImageUrl { get; init; }
        [Required]
        public int LessonCount { get; init; }
        [Required]
        public int CollectionCount { get; init; }
        [Required]
        public int CardCount { get; init; }
        [Required]
        public DateTime UpdatedAt { get; init; }
        public DateTime? OpenedAt { get; init; }
        [Required]
        public int FsrsDueCount { get; init; }
        [Required]
        public int FsrsNewCount { get; init; }
        public bool IsAdded { get; init; }
        public MasteryProgressPercentDto MasteryProgressPercent { get; init; }
    }
}
