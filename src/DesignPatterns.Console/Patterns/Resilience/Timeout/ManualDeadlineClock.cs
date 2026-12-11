namespace DesignPatterns.Console.Patterns.Resilience.Timeout;

public sealed class ManualDeadlineClock : TimeProvider
{
    private DeadlineTimer? _timer;

    public bool IsScheduled => _timer is { IsScheduled: true };

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        ArgumentNullException.ThrowIfNull(callback);
        if (IsScheduled)
        {
            throw new InvalidOperationException("The simulated clock supports one active deadline.");
        }

        _timer = new DeadlineTimer(callback, state, dueTime, period);
        return _timer;
    }

    public void Advance(TimeSpan elapsed)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(elapsed, TimeSpan.Zero);
        _timer?.Advance(elapsed);
    }

    private sealed class DeadlineTimer : ITimer
    {
        private static readonly TimeSpan Unscheduled = global::System.Threading.Timeout.InfiniteTimeSpan;

        private readonly TimerCallback _callback;
        private readonly object? _state;
        private TimeSpan? _remaining;
        private bool _disposed;

        public DeadlineTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            _callback = callback;
            _state = state;
            SetSchedule(dueTime, period);
        }

        public bool IsScheduled => _remaining.HasValue;

        public void Advance(TimeSpan elapsed)
        {
            if (_remaining is not { } remaining)
            {
                return;
            }

            if (elapsed < remaining)
            {
                _remaining = remaining - elapsed;
                return;
            }

            _remaining = null;
            _callback(_state);
        }

        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            if (_disposed)
            {
                return false;
            }

            SetSchedule(dueTime, period);
            return true;
        }

        public void Dispose()
        {
            _disposed = true;
            _remaining = null;
        }

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }

        private void SetSchedule(TimeSpan dueTime, TimeSpan period)
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(period, Unscheduled);
            ArgumentOutOfRangeException.ThrowIfLessThan(dueTime, Unscheduled);
            _remaining = dueTime == Unscheduled ? null : dueTime;
        }
    }
}
