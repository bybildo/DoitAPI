using Domain.Enums;

namespace Domain.Events
{
    public record StreakUpdatedEvent(long UserId, int CurrentStreak, FlameStatus TodayFlameStatus) : IDomainEvent;

}
