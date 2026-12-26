using Application.Interfaces.Events;
using Domain.Achievements;
using Domain.Events;

namespace Application.Achievement.Handlers
{
    public class LessonCreationErrorRule : IAchievementRule<LessonErrorEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.LessonCreationError;

        public Task<int?> EvaluateProgressAsync(LessonErrorEvent e, int currentProgress, CancellationToken ct)
        {
            return Task.FromResult<int?>(currentProgress + 1);
        }
    }
}
