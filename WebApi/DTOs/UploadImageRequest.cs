using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs
{
    public class UploadImageRequest
    {
        [Required]
        public string Key { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public IFormFile File { get; set; }
    }
}
