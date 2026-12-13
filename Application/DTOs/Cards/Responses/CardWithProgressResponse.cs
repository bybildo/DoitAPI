using Application.DTOs.Internal;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Responses
{
    public record CardWithProgressResponse
    {
        [Required]
        public int Index { get; init; }
        [Required]
        public required CardResponse Card { get; init; } = new() { Id = 0 , Definition = "" , Term = "" };
        [Required]
        public CardProgressResponse Progress { get; init; } = new();
    }
}
