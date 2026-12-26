namespace Domain.Events
{
    public record EnergyUpdateEvent(long UserId, double CurrentEnergy) : IDomainEvent;
}
