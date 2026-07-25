using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record UpdateLearningMemorizationRequest
    {
        [Required]
        public Guid LessonId { get; init; }

        [Required]
        public LearningMemorizationType MemorizationType { get; init; }
    }
}
