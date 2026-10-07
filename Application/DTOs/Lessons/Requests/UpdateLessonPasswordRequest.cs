using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record UpdateLessonPasswordRequest
    {
        [Required, MinLength(1), MaxLength(LessonConstants.MaxPasswordLength)]
        public string Password { get; set; }
    }
}
