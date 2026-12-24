using Domain.Achievements;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Achievements.Required
{
    public record UnclockAchievementRequest
    {
        [Required]
        public AchievementCodeType Code { get; init; }
    }
}
