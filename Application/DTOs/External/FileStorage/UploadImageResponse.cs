using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.External.FileStorage
{
    public record UploadImageResponse
    {
        [Required]
        public string Key { get; init; }
        [Required]
        public string Url { get; init; }
    }
}
