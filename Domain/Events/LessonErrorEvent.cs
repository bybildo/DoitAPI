namespace Domain.Events
{
    public record LessonErrorEvent(long UserId) : IDomainEvent;

}
