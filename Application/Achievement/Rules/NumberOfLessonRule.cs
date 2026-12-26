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
    public class NumberOfLessonRule : IAchievementRule<LessonCreatedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.NumberOfLesson;

        public Task<int?> EvaluateProgressAsync(LessonCreatedEvent e, int currentProgress, CancellationToken ct)
        {
            return Task.FromResult<int?>(currentProgress + 1);
        }
    }
}
