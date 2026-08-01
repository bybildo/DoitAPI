using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record UpdateLessonImageRequest
    {
        [Required]
         public Guid LessonId { get; init; }
        [Required]
         public IFormFile ImageFile { get; init; }
    }
}
