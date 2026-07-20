using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Responses
{
    public record CardResponse
    {
        [Required]
        public long Id { get; init; }
        [Required]
        public string Term { get; init; }
        [Required]
        public string Definition { get; init; }
    }
}
