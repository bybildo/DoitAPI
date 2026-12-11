using System.ComponentModel.DataAnnotations;
using Domain.Entities;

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
        [Required]
        public bool IsCustomTermAudio { get; init; }
        [Required]
        public bool IsCustomDefinitionAudio { get; init; }

        [Required]
        public int TermWordCount { get; init; } = 0;
        [Required]
        public int DefinitionWordCount { get; init; } = 0;
    }
}
