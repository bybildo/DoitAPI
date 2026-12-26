using Domain.Enums;

namespace Domain.Events
{
    public record CardProcessedEvent(
        long UserId,
        CardProgressStatusType PreviousState,
        CardProgressStatusType CurrentState,
        Rating Rating,
        int ScheduledDays,
        double DurationMs,
        int OverdueDays
        ) : IDomainEvent;
}
