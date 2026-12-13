using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Responses
{
    public record CardProgressResponse
    {
        [Required]
        public CardProgressStatusType Status { get; init; }
        [Required]
        public double Stability { get; init; }
        [Required]
        public double Difficulty { get; init; }
        [Required]
        public DateTime? NextRepetitionAt { get; init; }
        public int? DeadlineProgressPercent { get; init; }

        public CardProgressResponse()
        {
            Status = CardProgressStatusType.New;
            Stability = 0;
            NextRepetitionAt = null;
        }
    }
}
