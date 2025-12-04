using PaymentEngine.Application.Common.Interfaces;
using PaymentEngine.Domain.Events;
using Microsoft.Extensions.Logging;

namespace PaymentEngine.Infrastructure.Services;

public class EventPublisher : IEventPublisher
{
    private readonly ILogger<EventPublisher> _logger;

    public EventPublisher(ILogger<EventPublisher> logger)
    {
        _logger = logger;
    }

    public async Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default) where T : DomainEvent
    {
        // TODO: Implementar publicação real de eventos (RabbitMQ, Azure Service Bus, etc.)
        _logger.LogInformation("Event published: {EventType} - {EventId}", typeof(T).Name, domainEvent.Id);
        await Task.CompletedTask;
    }
}

