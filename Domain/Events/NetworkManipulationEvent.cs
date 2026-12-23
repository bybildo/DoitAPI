namespace Domain.Events
{
    public record NetworkManipulationEvent(long UserId) : IDomainEvent;
}
