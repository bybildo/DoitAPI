using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs
{
    public record UploadUserImageRequest
    {
        [Required]
        public IFormFile Image { get; set; }
    }
}
