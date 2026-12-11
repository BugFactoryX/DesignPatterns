namespace DesignPatterns.Console.Patterns.Resilience.Retry;

public sealed class RetryPolicy(int maxAttempts)
{
    private readonly int _maxAttempts = maxAttempts > 0
        ? maxAttempts
        : throw new ArgumentOutOfRangeException(nameof(maxAttempts));

    public T Execute<T>(Func<T> operation, Action<TimeSpan> beforeRetry)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(beforeRetry);

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return operation();
            }
            catch (TransientStockException) when (attempt < _maxAttempts)
            {
                beforeRetry(TimeSpan.FromSeconds(attempt));
            }
        }
    }
}
