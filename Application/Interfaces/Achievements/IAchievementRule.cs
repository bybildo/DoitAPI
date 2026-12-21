using Domain.Achievements;
using Domain.Events;

namespace Application.Interfaces.Events
{
    public interface IAchievementRule<in TEvent> where TEvent : IDomainEvent
    {
        AchievementCodeType Code { get; }
        Task<int?> EvaluateProgressAsync(TEvent e, int currentProgress, CancellationToken ct);
    }
}
