using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Statistics.Requests
{
    public record UpdateCardStatisticsRequest
    {
        [Required]
        public long CardId { get; init; }
        [Required]
        public bool IsCorrect { get; init; }
        [Required]
        public double DurationMs { get; init; }
        [Required]
        public TeachingMethodsType TeachingMethod { get; init; }
        public int? MistakesCount { get; init; } = 0;
        public string? UserAnswer { get; init; }
        public CardSideType? CardSide { get; init; } = CardSideType.Term;
    }
}
