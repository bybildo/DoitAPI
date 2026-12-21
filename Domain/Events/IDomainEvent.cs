namespace Domain.Events
{
    public interface IDomainEvent
    {
        long UserId { get; }
    }
}
