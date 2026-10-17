using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs
{
    public record UploadCollectionImageRequest
    {
        [Required]
        public Guid CollectionId { get; init; }
        [Required]
        public IFormFile ImageFile { get; init; }
    }
}
