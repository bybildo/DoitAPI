using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Responses
{
    public record CardProgressResponse
    {
        [Required]
        public CardProgressStatusType Status { get; init; }
        [Required]
        public int Percentage { get; init; }
        [Required]
        public DateTime? NextRepetitionAt { get; init; }

        public CardProgressResponse()
        {
            Status = CardProgressStatusType.New;
            Percentage = 0;
            NextRepetitionAt = null;
        }
    }
}
