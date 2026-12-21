namespace Domain.Achievements
{
    public record AchievementDefinition(AchievementCodeType Code, AchievementCategory Category, int[] Thresholds, bool IsSecret = false)
    {
        public int MaxLevel => Thresholds.Length;
        public bool IsTiered => Thresholds.Length > 1;
    }

    public static class AchievementRegistry
    {
        public static readonly IReadOnlyDictionary<AchievementCodeType, AchievementDefinition> All = new Dictionary<AchievementCodeType, AchievementDefinition>
            {
                [AchievementCodeType.FirstLessonCreated] = new (
                    Code: AchievementCodeType.FirstLessonCreated,
                    Category: AchievementCategory.Creation,
                    Thresholds: [1]
                ),

            };
    }
}
