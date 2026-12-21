using Application.Interfaces.Events;
using Domain.Events;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Achievement
{
    public class DomainEventPublisher(IServiceProvider serviceProvider) : IDomainEventPublisher
    {
        public async Task PublishAsync<TEvent>(TEvent domainEvent, CancellationToken ct) where TEvent : IDomainEvent
        {
            var handlers = serviceProvider.GetServices<IDomainEventHandler<TEvent>>();
            foreach (var handler in handlers)
            {
                await handler.HandleAsync(domainEvent, ct);
            }
        }
    }
}
