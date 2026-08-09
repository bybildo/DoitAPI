using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Responses
{
    public record CardResponse
    {
        [Required]
        public long Id { get; init; }
        public string Term { get; init; }
        public string Definition { get; init; }
        public string? TermImageUrl { get; init; } = null;
        public string? TermAudioUrl { get; init; } = null;
        public string? DefinitionImageUrl { get; init; } = null;
        public string? DefinitionAudioUrl { get; init; } = null;
    }
}
