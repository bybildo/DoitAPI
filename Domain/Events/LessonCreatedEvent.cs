using Domain.ValueObjects;

namespace Domain.Events
{
    public record LessonCreatedEvent(long UserId, string LessonTitle, LanguageDirection? LanguageDirection, bool IsGenerated) : IDomainEvent;
}
