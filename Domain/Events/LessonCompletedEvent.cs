namespace Domain.Events
{
    public record LessonCompletedEvent(long UserId, long LessonId, DateOnly? Deadline) : IDomainEvent;
}
