using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record UpdateFavoriteRequest
    {
        [Required]
        public Guid LessonId { get; set; }
        [Required]
        public bool IsFavorite { get; set; }
    }
}
