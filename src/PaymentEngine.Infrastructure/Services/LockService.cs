using PaymentEngine.Application.Common.Interfaces;
using System.Collections.Concurrent;

namespace PaymentEngine.Infrastructure.Services;

public class LockService : ILockService
{
    private static readonly ConcurrentDictionary<Guid, SemaphoreSlim> _locks = new();

    public async Task<IDisposable> AcquireLockAsync(Guid accountId, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        var semaphore = _locks.GetOrAdd(accountId, _ => new SemaphoreSlim(1, 1));
        var timeoutValue = timeout ?? TimeSpan.FromSeconds(30);

        var acquired = await semaphore.WaitAsync(timeoutValue, cancellationToken);
        if (!acquired)
        {
            throw new TimeoutException($"Could not acquire lock for account {accountId} within {timeoutValue}");
        }

        return new LockRelease(semaphore);
    }

    private class LockRelease : IDisposable
    {
        private readonly SemaphoreSlim _semaphore;

        public LockRelease(SemaphoreSlim semaphore)
        {
            _semaphore = semaphore;
        }

        public void Dispose()
        {
            _semaphore.Release();
        }
    }
}

