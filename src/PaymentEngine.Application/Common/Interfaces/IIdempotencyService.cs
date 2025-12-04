namespace PaymentEngine.Application.Common.Interfaces;

public interface IIdempotencyService
{
    Task<bool> IsProcessedAsync(string referenceId, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(string referenceId, Guid transactionId, CancellationToken cancellationToken = default);
}

