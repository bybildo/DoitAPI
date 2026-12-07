using Application.DTOs.Search.Requests;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record SearchAddableLessonRequest : SearchRequest
    {
        [Required]
        public Guid TargetCollectionId { get; set; }
    }
}
