namespace Domain.Events
{
    public record LessonEditedEvent(long UserId, bool IsOnlyTitleChanged) : IDomainEvent;
}
