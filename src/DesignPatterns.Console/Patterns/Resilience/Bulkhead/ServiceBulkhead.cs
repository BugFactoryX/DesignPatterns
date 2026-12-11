namespace DesignPatterns.Console.Patterns.Resilience.Bulkhead;

public sealed class ServiceBulkhead(int capacity) : IDisposable
{
    private readonly SemaphoreSlim _slots = capacity > 0
        ? new SemaphoreSlim(capacity, capacity)
        : throw new ArgumentOutOfRangeException(nameof(capacity));

    public async Task<bool> TryRunAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(operation);
        if (!await _slots.WaitAsync(0, cancellationToken))
        {
            return false;
        }

        try
        {
            await operation(cancellationToken);
            return true;
        }
        finally
        {
            _slots.Release();
        }
    }

    public void Dispose() => _slots.Dispose();
}
