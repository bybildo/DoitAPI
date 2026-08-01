using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Request
{
    public record CardRequest
    {
        [Required, MaxLength(LessonConstants.MaxLetterInCardLength)]
        public string Term { get; init; }

        [Required, MaxLength(LessonConstants.MaxLetterInCardLength)]
        public string Definition { get; init; }
    }
}
