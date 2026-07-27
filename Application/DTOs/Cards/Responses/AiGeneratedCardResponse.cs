using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Responses
{
    public record AiGeneratedCardResponse
    {
        [Required]
        public string Term { get; init; }
        [Required]
        public string Definition { get; init; }
    }
}
