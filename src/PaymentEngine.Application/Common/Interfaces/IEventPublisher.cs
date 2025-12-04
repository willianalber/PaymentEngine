using PaymentEngine.Domain.Events;

namespace PaymentEngine.Application.Common.Interfaces;

public interface IEventPublisher
{
    Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default) where T : DomainEvent;
}

