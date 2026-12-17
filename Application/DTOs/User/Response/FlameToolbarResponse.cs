using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Response
{
    public record FlameToolbarResponse
    {
        [Required]
        public double SparkMinEnergy { get; init; }
        [Required]
        public double FlameMinEnergy { get; init; }
        [Required]
        public double MaxFlameMinEnergy { get; init; }

        [Required]
        public List<FlameStatus> WeekStatuses { get; init; } = [];

        [Required]
        public int CurrentFreezes { get; init; }
        [Required]
        public int MaxFreezes { get; init; }
        [Required]
        public int DaysToFreeze { get; init; }
    }
}
