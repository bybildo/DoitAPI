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
        public int Progress { get; init; }
        [Required]
        public int LessonCount { get; init; }
        [Required]
        public int CollectionCount { get; init; }

        public DateTime? OpenedAt { get; init; }
        public bool? IsAdded { get; init; }
    }
}
