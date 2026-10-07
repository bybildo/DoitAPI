using Domain.Constants;
using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Request
{
    public record SetPrivacyCollectionRequest
    {
        [Required]
        public Guid CollectionId { get; set; }

        [Required]
        public PrivacyType PrivacyType { get; set; }

        [MinLength(1), MaxLength(LessonConstants.MaxPasswordLength)]
        public string? Password { get; set; }

        public List<Guid> UsersIds { get; set; } = new List<Guid>();
    }
}
