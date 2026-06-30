using System.Text.Json.Serialization;

namespace Application.DTOs.Internal
{
    public record GoogleUserInfoDTO
    {
        public string? Email { get; init; }
        public string? Name { get; init; }
        [JsonPropertyName("picture")]
        public string? PictureUrl { get; init; }   
    }
}
