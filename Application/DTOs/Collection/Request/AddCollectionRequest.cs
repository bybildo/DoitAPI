using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Request
{
    public record AddCollectionRequest
    {
        [Required, MaxLength(LessonConstants.MaxTitleLength)]
        public string Title { get; init; }

        [MaxLength(LessonConstants.MaxDescriptionLength)]
        public string Description { get; init; } = "";

        public Guid? ParentId { get; init; } = null;
    }
}
