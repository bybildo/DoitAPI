using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record UpdateLessonRequest : BaseLessonRequest
    {
        [Required]
        public Guid FromLessonId { get; init; }
    }
}
