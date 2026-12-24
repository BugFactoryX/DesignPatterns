namespace DesignPatterns.Console.Patterns.Resilience.CircuitBreaker;

public sealed class CircuitBreaker
{
    private readonly int _failureLimit;
    private readonly TimeSpan _cooldown;
    private readonly Func<DateTimeOffset> _now;
    private int _consecutiveFailures;
    private DateTimeOffset? _openedAt;
    private int _isExecuting;
    private volatile CircuitState _state = CircuitState.Closed;

    public CircuitBreaker(int failureLimit, TimeSpan cooldown, Func<DateTimeOffset> now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(failureLimit);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(cooldown, TimeSpan.Zero);
        ArgumentNullException.ThrowIfNull(now);
        _failureLimit = failureLimit;
        _cooldown = cooldown;
        _now = now;
    }

    public CircuitState State => _state;

    public CircuitOutcome Execute(Func<bool> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        if (Interlocked.CompareExchange(ref _isExecuting, 1, 0) != 0)
        {
            return CircuitOutcome.Blocked;
        }

        try
        {
            return ExecuteAttempt(operation);
        }
        finally
        {
            Volatile.Write(ref _isExecuting, 0);
        }
    }

    private CircuitOutcome ExecuteAttempt(Func<bool> operation)
    {
        if (State == CircuitState.Open)
        {
            var now = _now();
            if (_openedAt is not { } openedAt)
            {
                _openedAt = now;
                return CircuitOutcome.Blocked;
            }

            if (now - openedAt < _cooldown)
            {
                return CircuitOutcome.Blocked;
            }

            _state = CircuitState.HalfOpen;
        }

        bool succeeded;
        try
        {
            succeeded = operation();
        }
        catch
        {
            if (State == CircuitState.HalfOpen)
            {
                try
                {
                    Open();
                }
                catch
                {
                    // The original probe exception takes precedence over a clock failure.
                }
            }

            throw;
        }

        if (succeeded)
        {
            _consecutiveFailures = 0;
            _state = CircuitState.Closed;
            return CircuitOutcome.Succeeded;
        }

        _consecutiveFailures++;
        if (State == CircuitState.HalfOpen || _consecutiveFailures >= _failureLimit)
        {
            Open();
        }

        return CircuitOutcome.Failed;
    }

    private void Open()
    {
        _consecutiveFailures = 0;
        _openedAt = null;
        _state = CircuitState.Open;
        _openedAt = _now();
    }
}
