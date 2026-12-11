namespace DesignPatterns.Console.Patterns.Resilience.CircuitBreaker;

public sealed class CircuitBreaker
{
    private readonly int _failureLimit;
    private readonly TimeSpan _cooldown;
    private readonly Func<DateTimeOffset> _now;
    private int _consecutiveFailures;
    private DateTimeOffset _openedAt;

    public CircuitBreaker(int failureLimit, TimeSpan cooldown, Func<DateTimeOffset> now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(failureLimit);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(cooldown, TimeSpan.Zero);
        ArgumentNullException.ThrowIfNull(now);
        _failureLimit = failureLimit;
        _cooldown = cooldown;
        _now = now;
    }

    public CircuitState State { get; private set; } = CircuitState.Closed;

    public CircuitOutcome Execute(Func<bool> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        if (State == CircuitState.HalfOpen)
        {
            return CircuitOutcome.Blocked;
        }

        if (State == CircuitState.Open)
        {
            if (_now() - _openedAt < _cooldown)
            {
                return CircuitOutcome.Blocked;
            }

            State = CircuitState.HalfOpen;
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
                Open();
            }

            throw;
        }

        if (succeeded)
        {
            _consecutiveFailures = 0;
            State = CircuitState.Closed;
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
        _openedAt = _now();
        State = CircuitState.Open;
    }
}
