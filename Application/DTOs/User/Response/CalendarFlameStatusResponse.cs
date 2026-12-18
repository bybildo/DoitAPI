using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Response
{
    public record CalendarFlameStatusResponse
    {
        [Required]
        public DateOnly Date { get; init; }
        [Required]
        public FlameStatus FlameStatus { get; init; }
    }
}
