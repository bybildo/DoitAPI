using Application.Interfaces.Events;
using Domain.Achievements;
using Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Achievement.Rules
{
    public class EarlyBirdDeadlineRule : IAchievementRule<LessonCompletedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.EarlyBirdDeadline;

        public Task<int?> EvaluateProgressAsync(LessonCompletedEvent e, int currentProgress, CancellationToken ct)
        {
            if (!e.Deadline.HasValue)
                return Task.FromResult<int?>(null);

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (today > e.Deadline.Value)
                return Task.FromResult<int?>(null);

            return Task.FromResult<int?>(currentProgress + 1);
        }
    }
}
