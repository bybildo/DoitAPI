using Application.Interfaces.Events;
using Domain.Achievements;
using Domain.Events;

namespace Application.Achievement.Handlers
{
    public class LessonGeneratedRule : IAchievementRule<LessonCreatedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.LessonGenerated;

        public Task<int?> EvaluateProgressAsync(LessonCreatedEvent e, int currentProgress, CancellationToken ct)
        {
            return Task.FromResult<int?>(e.IsGenerated ? 1 : null);
        }
    }
}
