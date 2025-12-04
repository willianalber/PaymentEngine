namespace PaymentEngine.Application.Common.Interfaces;

public interface ILockService
{
    Task<IDisposable> AcquireLockAsync(Guid accountId, TimeSpan? timeout = null, CancellationToken cancellationToken = default);
}

