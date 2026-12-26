using Application.Interfaces.Events;
using Application.Interfaces.Repositories;
using Domain.Achievements;
using Domain.Events;

namespace Application.Achievement.Handlers
{
    public class DuplicateLessonTitleRule(ILessonRepository _lessonRepository) : IAchievementRule<LessonCreatedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.DuplicateLessonTitle;

        public async Task<int?> EvaluateProgressAsync(LessonCreatedEvent e, int currentProgress, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(e.LessonTitle))
                return null;

            bool alreadyExists = await _lessonRepository.IsLessonAlreadyInUserExistAsync(e.UserId, e.LessonTitle, ct);

            return alreadyExists ? 1 : null;
        }
    }
}
