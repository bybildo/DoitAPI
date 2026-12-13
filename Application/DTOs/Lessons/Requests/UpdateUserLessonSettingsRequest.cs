using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record UpdateUserLessonSettingsRequest
    {
        [Required] public Guid LessonId { get; init; }
        public DateOnly? Deadline { get; init; }
        public bool? IsEnergyIgnore { get; init; }
    }
}
