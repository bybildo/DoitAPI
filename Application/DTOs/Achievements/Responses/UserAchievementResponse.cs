using Domain.Achievements;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Achievements.Responses
{
    public record UserAchievementResponse
    {
        [Required] public AchievementCodeType? Code { get; init; }
        [Required] public AchievementCategoryType Category { get; init; }
        [Required] public bool IsSecret { get; init; }
        [Required] public bool IsUnlocked { get; init; }
        [Required] public int CurrentProgress { get; init; }
        [Required] public int UnlockedLevel { get; init; }
        [Required] public int MaxLevel { get; init; }
        [Required] public int? NextThreshold { get; init; }
        [Required] public IReadOnlyList<int>? Thresholds { get; init; }
        [Required] public DateTime? LastUnlockedAt { get; init; }
    }
}
