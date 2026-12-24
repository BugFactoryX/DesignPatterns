namespace DesignPatterns.Console.Patterns.Resilience.Timeout;

public sealed class ManualDeadlineClock : TimeProvider
{
    private const string ActiveDeadlineMessage = "The simulated clock supports one active deadline.";

    private DeadlineTimer? _timer;

    public bool IsScheduled => _timer is not null;

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return new DeadlineTimer(this, callback, state, dueTime, period);
    }

    public void Advance(TimeSpan elapsed)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(elapsed, TimeSpan.Zero);
        _timer?.Advance(elapsed);
    }

    private void Schedule(DeadlineTimer timer)
    {
        if (_timer is not null && !ReferenceEquals(_timer, timer))
        {
            throw new InvalidOperationException(ActiveDeadlineMessage);
        }

        _timer = timer;
    }

    private void Unschedule(DeadlineTimer timer)
    {
        if (ReferenceEquals(_timer, timer))
        {
            _timer = null;
        }
    }

    private sealed class DeadlineTimer : ITimer
    {
        private static readonly TimeSpan Unscheduled = global::System.Threading.Timeout.InfiniteTimeSpan;

        private readonly ManualDeadlineClock _clock;
        private readonly TimerCallback _callback;
        private readonly object? _state;
        private TimeSpan? _remaining;
        private bool _disposed;

        public DeadlineTimer(ManualDeadlineClock clock, TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            _clock = clock;
            _callback = callback;
            _state = state;
            SetSchedule(dueTime, period);
        }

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

            Unschedule();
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
            Unschedule();
        }

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }

        private void SetSchedule(TimeSpan dueTime, TimeSpan period)
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(period, Unscheduled);
            if (dueTime == Unscheduled)
            {
                Unschedule();
                return;
            }

            ArgumentOutOfRangeException.ThrowIfLessThan(dueTime, TimeSpan.Zero);
            _clock.Schedule(this);
            _remaining = dueTime;
        }

        private void Unschedule()
        {
            _remaining = null;
            _clock.Unschedule(this);
        }
    }
}
