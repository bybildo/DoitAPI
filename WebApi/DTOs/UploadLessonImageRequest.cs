using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record UploadLessonImageRequest
    {
        [Required]
         public Guid LessonId { get; init; }
        [Required]
         public IFormFile ImageFile { get; init; }
    }
}
