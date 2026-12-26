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
                AllowClientUnlocking: true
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
            [AchievementCodeType.NightOwl] = new(
                Code: AchievementCodeType.NightOwl,
                Category: AchievementCategoryType.Secret,
                Thresholds: [1],
                IsSecret: true
            ),
            [AchievementCodeType.NumberOfLesson] = new(
                Code: AchievementCodeType.NumberOfLesson,
                Category: AchievementCategoryType.Creation,
                Thresholds: [5, 25, 100]
            ),
            [AchievementCodeType.WelcomeBack] = new(
                Code: AchievementCodeType.WelcomeBack,
                Category: AchievementCategoryType.Secret,
                Thresholds: [1],
                IsSecret: true
            ),
            [AchievementCodeType.LessonExporter] = new(
                Code: AchievementCodeType.LessonExporter,
                Category: AchievementCategoryType.Creation,
                Thresholds: [1],
                IsSecret: true,
                AllowClientUnlocking: true
            ),
            [AchievementCodeType.LessonCreationError] = new(
                Code: AchievementCodeType.LessonCreationError,
                Category: AchievementCategoryType.Secret,
                Thresholds: [1],
                IsSecret: true
            ),
            [AchievementCodeType.OverchargedEnergy] = new(
                Code: AchievementCodeType.OverchargedEnergy,
                Category: AchievementCategoryType.Discipline,
                Thresholds: [100]            
            ),
            [AchievementCodeType.MaxFlameStreak] = new(
                Code: AchievementCodeType.MaxFlameStreak,
                Category: AchievementCategoryType.Discipline,
                Thresholds: [7, 30, 183, 365]
            ),
            [AchievementCodeType.OverdueReview] = new(
                Code: AchievementCodeType.OverdueReview,
                Category: AchievementCategoryType.Fsrs,
                Thresholds: [1]
            ),
            [AchievementCodeType.DuplicateLessonTitle] = new(
                Code: AchievementCodeType.DuplicateLessonTitle,
                Category: AchievementCategoryType.Secret,
                Thresholds: [1],
                IsSecret: true            
            ),
            [AchievementCodeType.OnlyTitleEdit] = new(
                Code: AchievementCodeType.OnlyTitleEdit,
                Category: AchievementCategoryType.Secret,
                Thresholds: [1],
                IsSecret: true           
            ),
            [AchievementCodeType.EarlyBirdDeadline] = new(
                Code: AchievementCodeType.EarlyBirdDeadline,
                Category: AchievementCategoryType.Fsrs,
                Thresholds: [1]
            ),
            [AchievementCodeType.Polyglot] = new(
                Code: AchievementCodeType.Polyglot,
                Category: AchievementCategoryType.Creation,
                Thresholds: [3]
            ),
            [AchievementCodeType.AccuracyStreak] = new(
                Code: AchievementCodeType.AccuracyStreak,
                Category: AchievementCategoryType.Fsrs,
                Thresholds: [10, 25, 50]
            ),
            [AchievementCodeType.LessonGenerated] = new(
                Code: AchievementCodeType.LessonGenerated,
                Category: AchievementCategoryType.Creation,
                Thresholds: [1]
            ),
        };
    }
}
