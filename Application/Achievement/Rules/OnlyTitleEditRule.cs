using Application.Interfaces.Events;
using Domain.Achievements;
using Domain.Events;

namespace Application.Achievement.Handlers
{
    public class OnlyTitleEditRule : IAchievementRule<LessonEditedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.OnlyTitleEdit;

        public Task<int?> EvaluateProgressAsync(LessonEditedEvent e, int currentProgress, CancellationToken ct)
        {
            return Task.FromResult<int?>(currentProgress + 1);
        }
    }
}
