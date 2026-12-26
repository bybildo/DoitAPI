namespace Domain.Achievements
{
    /*
    * Чекліст додавання нового досягнення:
    * 1. Додати нове значення в цей enum
    * 2. Зареєструвати категорію та AchievementRegistry.cs.
    * 3. Створити івент пов'язаний з дією для досягнення та викликати IDomainEventPublisher _eventPublisher.PublishAsync(...) у потрібному сервісі до SaveChangesAsync().
    * 4. Створити клас правила IAchievementRule<TEvent> у Application/Achievement/Rules/.
    * 5. Зареєструвати правило в Program.cs
    * 6. Оновити json вивід на фронтенді
    */

    public enum AchievementCodeType : short
    {
        FirstLessonCreated = 1,
        ReviewCardsCount,
        NetworkExplorer,
        FirstQuizletImport,
        AudioObsessed,
        TrophyTapper,
        NightOwl,
        NumberOfLesson,
        WelcomeBack,
        LessonExporter,
        LessonCreationError,
        OverchargedEnergy,
        MaxFlameStreak,
        OverdueReview,
        DuplicateLessonTitle,
        OnlyTitleEdit,
        EarlyBirdDeadline,
        Polyglot,
        AccuracyStreak,

        LessonGenerated
    }
}
