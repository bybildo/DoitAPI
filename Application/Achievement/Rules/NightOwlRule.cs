using Application.Interfaces.Events;
using Application.Utils;
using Domain.Achievements;
using Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Achievement.Rules
{
    public class NightOwlRule(IUserTimezoneContext timezoneContext) : IAchievementRule<CardProcessedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.NightOwl;

        public Task<int?> EvaluateProgressAsync(CardProcessedEvent e, int currentProgress, CancellationToken ct)
        {
            var localTime = TimezoneUtils.GetUserLocalTime(timezoneContext.TimezoneId);
            bool isNightTime = localTime.Hour >= 0 && localTime.Hour < 5;

            return Task.FromResult<int?>(isNightTime ? 1 : null);
        }
    }
}
