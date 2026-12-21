namespace Domain.Events
{
    public record LessonCreatedEvent(long UserId) : IDomainEvent;
}
