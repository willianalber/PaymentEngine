using Polly;
using Polly.Retry;

namespace PaymentEngine.Infrastructure.Services;

public static class RetryService
{
    public static AsyncRetryPolicy CreateRetryPolicy(int maxRetries = 3, int baseDelayMs = 100)
    {
        return Policy
            .Handle<Exception>(ex => !(ex is ArgumentException || ex is InvalidOperationException))
            .WaitAndRetryAsync(
                retryCount: maxRetries,
                sleepDurationProvider: retryAttempt => TimeSpan.FromMilliseconds(baseDelayMs * Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    // Log retry attempt
                });
    }
}

