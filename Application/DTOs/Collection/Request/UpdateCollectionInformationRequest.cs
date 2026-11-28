using Domain.Constants;
using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Request
{
    public record UpdateCollectionInformationRequest
    {
        [Required]
        public Guid CollectionId { get; init; } 
        public string? Title { get; init; }
        public string? Description { get; init; }
        public PrivacyType? Privacy { get; init; }
        [MinLength(1), MaxLength(LessonConstants.MaxPasswordLength)]
        public string? Password { get; set; }
        public List<Guid> UsersIds { get; set; } = new List<Guid>();
    }
}
