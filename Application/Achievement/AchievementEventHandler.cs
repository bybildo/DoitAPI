using Application.Interfaces.Events;
using Application.Interfaces.Repositories;
using Domain.Achievements;
using Domain.Entities;
using Domain.Events;

namespace Application.Achievement
{
    public class AchievementEventHandler<TEvent>(IEnumerable<IAchievementRule<TEvent>> rules, IUserAchievementRepository repository, AchievementNotificationContext notificationContext) : IDomainEventHandler<TEvent> where TEvent : IDomainEvent
    {
        public async Task HandleAsync(TEvent e, CancellationToken ct)
        {
            foreach (var rule in rules)
            {
                var definition = AchievementRegistry.All[rule.Code];
                var achievement = await repository.GetByUserAndCodeAsync(e.UserId, rule.Code, ct);

                if (achievement is not null && achievement.UnlockedLevel >= definition.MaxLevel)
                    continue;

                int currentProgress = achievement?.CurrentProgress ?? 0;
                int? newProgress = await rule.EvaluateProgressAsync(e, currentProgress, ct);

                if (newProgress is null || newProgress <= currentProgress)
                    continue;

                if (achievement is null)
                {
                    achievement = new UserAchievement { UserId = e.UserId, Code = rule.Code };
                    await repository.AddAsync(achievement, ct);
                }

                achievement.CurrentProgress = newProgress.Value;

                int nextLevel = achievement.UnlockedLevel;
                while (nextLevel < definition.MaxLevel && achievement.CurrentProgress >= definition.Thresholds[nextLevel])
                {
                    nextLevel++;
                }

                if (nextLevel > achievement.UnlockedLevel)
                {
                    achievement.UnlockedLevel = nextLevel;
                    achievement.LastUnlockedAt = DateTime.UtcNow;
                    notificationContext.Add(rule.Code, nextLevel, definition.IsSecret);
                }
            }
        }
    }
}
