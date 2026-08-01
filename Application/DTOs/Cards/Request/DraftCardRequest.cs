using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Request
{
    public record DraftCardRequest
    {
        [MaxLength(LessonConstants.MaxLetterInCardLength)]
        public string? Term { get; init; }

        [MaxLength(LessonConstants.MaxLetterInCardLength)]
        public string? Definition { get; init; }
    }
}
