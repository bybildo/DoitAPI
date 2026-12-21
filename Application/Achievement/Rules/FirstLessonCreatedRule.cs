using Application.Interfaces.Events;
using Domain.Achievements;
using Domain.Events;

namespace Application.Achievement.Handlers
{
    public class FirstLessonCreatedRule : IAchievementRule<LessonCreatedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.FirstLessonCreated;

        public Task<int?> EvaluateProgressAsync(LessonCreatedEvent e, int currentProgress, CancellationToken ct)
        {
            return Task.FromResult<int?>(currentProgress + 1);
        }
    }
}
