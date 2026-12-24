namespace Domain.Achievements
{
    public record AchievementDefinition(AchievementCodeType Code, AchievementCategoryType Category, int[] Thresholds, bool IsSecret = false, bool AllowClientUnlocking = false)
    {
        public int MaxLevel => Thresholds.Length;
        public bool IsTiered => Thresholds.Length > 1;
    }

    public static class AchievementRegistry
    {
        public static readonly IReadOnlyDictionary<AchievementCodeType, AchievementDefinition> All = new Dictionary<AchievementCodeType, AchievementDefinition>
        {
            [AchievementCodeType.FirstLessonCreated] = new(
                    Code: AchievementCodeType.FirstLessonCreated,
                    Category: AchievementCategoryType.Creation,
                    Thresholds: [1]
            ),

            [AchievementCodeType.ReviewCardsCount] = new(
                    Code: AchievementCodeType.ReviewCardsCount,
                    Category: AchievementCategoryType.Fsrs,
                    Thresholds: [100, 500, 5000]
            ),

            [AchievementCodeType.NetworkExplorer] = new(
                    Code: AchievementCodeType.NetworkExplorer,
                    Category: AchievementCategoryType.Secret,
                    Thresholds: [1],
                    IsSecret: true
            ),

            [AchievementCodeType.FirstQuizletImport] = new(
                    Code: AchievementCodeType.FirstQuizletImport,
                    Category: AchievementCategoryType.Secret,
                    Thresholds: [1],
                    IsSecret: true,
                    AllowClientUnlocking: false
            ),

            [AchievementCodeType.AudioObsessed] = new(
                    Code: AchievementCodeType.AudioObsessed,
                    Category: AchievementCategoryType.Secret,
                    Thresholds: [1],
                    IsSecret: true,
                    AllowClientUnlocking: true
            ),

            [AchievementCodeType.TrophyTapper] = new(
                    Code: AchievementCodeType.TrophyTapper,
                    Category: AchievementCategoryType.Secret,
                    Thresholds: [1],
                    IsSecret: true,
                    AllowClientUnlocking: true
            ),
        };
    }
}
