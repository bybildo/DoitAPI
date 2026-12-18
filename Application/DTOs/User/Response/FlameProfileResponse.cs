using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Response
{
    public record FlameProfileResponse
    {
        [Required] public FlameStatus CurrentStatusType { get; init; }
        [Required] public int CurrentStreakCount { get; init; }

        [Required] public int SparkCount { get; init; }
        [Required] public int FlameCount { get; init; }
        [Required] public int MaxFlameCount { get; init; }

        public List<CalendarFlameStatusResponse>? CalendarStatuses { get; init; }
    }
}
