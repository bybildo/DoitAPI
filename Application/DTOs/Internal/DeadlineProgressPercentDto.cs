using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Internal
{
    public record DeadlineProgressPercentDto
    {
        [Required] public DateOnly Deadline { get; init; }
        [Required] public int ProgressPercent { get; init; }
    }
}
