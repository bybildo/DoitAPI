using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.External.FileStorage
{
    public record UploadAudioResponse<T>
    {
        [Required]
        public T Key { get; init; }
        [Required]
        public string Name { get; init; }
        [Required]
        public string Url { get; init; }
    }
}
