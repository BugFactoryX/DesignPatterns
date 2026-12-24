namespace DesignPatterns.Tests.Resilience;

public sealed class TimeoutTests
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task ResponseBeforeDeadlineReturnsTheValueAndDisposalUnschedulesTheTimerAsync()
    {
        var clock = new ManualDeadlineClock();
        var response = new TaskCompletionSource<decimal>(TaskCreationOptions.RunContinuationsAsynchronously);
        CancellationToken requestToken;
        using (var deadline = new RequestDeadline(Limit, clock, CancellationToken.None))
        {
            requestToken = deadline.RequestToken;
            var wait = deadline.WaitAsync(response.Task);
            clock.Advance(Limit - TimeSpan.FromTicks(1));

            Assert.False(wait.IsCompleted);
            Assert.True(clock.IsScheduled);
            response.SetResult(24m);
            Assert.Equal(24m, await wait);
        }

        Assert.False(clock.IsScheduled);
        clock.Advance(Limit);
        Assert.False(requestToken.IsCancellationRequested);
    }

    [Fact]
    public async Task ElapsedDeadlineCancelsTheRequestTokenWhileTheOriginalTaskCanFinishLaterAsync()
    {
        var clock = new ManualDeadlineClock();
        using var deadline = new RequestDeadline(Limit, clock, CancellationToken.None);
        var response = new TaskCompletionSource<decimal>(TaskCreationOptions.RunContinuationsAsynchronously);
        var wait = deadline.WaitAsync(response.Task);

        clock.Advance(Limit);

        try
        {
            var failure = await Assert.ThrowsAsync<TimeoutException>(() => wait);
            var cancellation = Assert.IsAssignableFrom<OperationCanceledException>(failure.InnerException);
            Assert.Equal(deadline.RequestToken, cancellation.CancellationToken);
            Assert.True(deadline.RequestToken.IsCancellationRequested);
            Assert.False(response.Task.IsCompleted);
        }
        finally
        {
            response.SetResult(31m);
        }

        Assert.Equal(31m, await response.Task);
    }

    [Fact]
    public async Task WaitingAfterDeadlineRejectsAPendingRequestAsync()
    {
        var clock = new ManualDeadlineClock();
        using var deadline = new RequestDeadline(Limit, clock, CancellationToken.None);
        var response = new TaskCompletionSource<decimal>(TaskCreationOptions.RunContinuationsAsynchronously);
        clock.Advance(Limit + TimeSpan.FromTicks(1));

        try
        {
            await Assert.ThrowsAsync<TimeoutException>(() => deadline.WaitAsync(response.Task));
            Assert.False(response.Task.IsCompleted);
        }
        finally
        {
            response.SetResult(31m);
        }

        Assert.Equal(31m, await response.Task);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task AResponseCompletedAtOrAfterDeadlineCannotBypassTheWaitDeadlineAsync(int ticksPastDeadline)
    {
        var clock = new ManualDeadlineClock();
        using var deadline = new RequestDeadline(Limit, clock, CancellationToken.None);
        var response = new TaskCompletionSource<decimal>(TaskCreationOptions.RunContinuationsAsynchronously);
        clock.Advance(Limit + TimeSpan.FromTicks(ticksPastDeadline));
        response.SetResult(31m);

        await Assert.ThrowsAsync<TimeoutException>(() => deadline.WaitAsync(response.Task));

        Assert.Equal(31m, await response.Task);
    }

    [Fact]
    public async Task AResponseCompletedInTimeIsRejectedWhenWaitingStartsAfterDeadlineAsync()
    {
        var clock = new ManualDeadlineClock();
        using var deadline = new RequestDeadline(Limit, clock, CancellationToken.None);
        var response = Task.FromResult(24m);

        clock.Advance(Limit + TimeSpan.FromTicks(1));

        await Assert.ThrowsAsync<TimeoutException>(() => deadline.WaitAsync(response));
    }

    [Fact]
    public async Task CallerCancellationPreservesTheCallerTokenAndSignalsTheServiceAsync()
    {
        var clock = new ManualDeadlineClock();
        using var caller = new CancellationTokenSource();
        using var deadline = new RequestDeadline(Limit, clock, caller.Token);
        var response = new TaskCompletionSource<decimal>(TaskCreationOptions.RunContinuationsAsynchronously);
        var requestToken = deadline.RequestToken;
        using var registration = requestToken.Register(() => response.SetCanceled(requestToken));
        var wait = deadline.WaitAsync(response.Task);

        await caller.CancelAsync();

        var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => wait);
        Assert.Equal(caller.Token, cancellation.CancellationToken);
        Assert.True(response.Task.IsCanceled);
        Assert.True(clock.IsScheduled);
    }

    [Fact]
    public async Task CallerCancellationTakesPriorityWhenTheDeadlineHasAlsoExpiredAsync()
    {
        var clock = new ManualDeadlineClock();
        using var caller = new CancellationTokenSource();
        using var deadline = new RequestDeadline(Limit, clock, caller.Token);
        clock.Advance(Limit);
        await caller.CancelAsync();
        var response = Task.FromResult(24m);

        var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => deadline.WaitAsync(response));

        Assert.Equal(caller.Token, cancellation.CancellationToken);
    }

    [Fact]
    public async Task AServiceFaultKeepsItsOriginalExceptionAsync()
    {
        using var deadline = new RequestDeadline(Limit, new ManualDeadlineClock(), CancellationToken.None);
        var serviceFailure = new TimeoutException("The service timed out in its own dependency.");
        var response = Task.FromException<decimal>(serviceFailure);

        var failure = await Assert.ThrowsAsync<TimeoutException>(() => deadline.WaitAsync(response));

        Assert.Same(serviceFailure, failure);
    }

    [Fact]
    public async Task ServiceCancellationKeepsItsIndependentTokenAsync()
    {
        using var service = new CancellationTokenSource();
        using var deadline = new RequestDeadline(Limit, new ManualDeadlineClock(), CancellationToken.None);
        await service.CancelAsync();
        var response = Task.FromCanceled<decimal>(service.Token);

        var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => deadline.WaitAsync(response));

        Assert.Equal(service.Token, cancellation.CancellationToken);
        Assert.False(deadline.RequestToken.IsCancellationRequested);
    }

    [Fact]
    public void AnInactiveTimerCanBeCreatedWhileAnotherDeadlineIsActive()
    {
        var clock = new ManualDeadlineClock();
        var callbacks = 0;
        var unscheduled = global::System.Threading.Timeout.InfiniteTimeSpan;
        using var active = clock.CreateTimer(_ => callbacks++, null, Limit, unscheduled);

        using var inactive = clock.CreateTimer(_ => callbacks++, null, unscheduled, unscheduled);
        Assert.Throws<InvalidOperationException>(() => inactive.Change(Limit, unscheduled));
        clock.Advance(Limit);

        Assert.Equal(1, callbacks);
        Assert.False(clock.IsScheduled);
        Assert.True(inactive.Change(Limit, unscheduled));
        clock.Advance(Limit);
        Assert.Equal(2, callbacks);
    }

    [Fact]
    public void InvalidNegativeDelayLeavesAnExistingDeadlineIntact()
    {
        var clock = new ManualDeadlineClock();
        var callbacks = 0;
        var unscheduled = global::System.Threading.Timeout.InfiniteTimeSpan;
        var negative = TimeSpan.FromTicks(-1);
        using var active = clock.CreateTimer(_ => callbacks++, null, Limit, unscheduled);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => active.Change(negative, unscheduled));

        Assert.Equal("dueTime", exception.ParamName);
        clock.Advance(TimeSpan.Zero);
        Assert.Equal(0, callbacks);
        clock.Advance(Limit);
        Assert.Equal(1, callbacks);
        Assert.False(clock.IsScheduled);
    }

    [Fact]
    public void APreviouslyUnscheduledTimerCanBeArmedAfterAnotherTimerIsDisposed()
    {
        var clock = new ManualDeadlineClock();
        var earlierCallbacks = 0;
        var unscheduled = global::System.Threading.Timeout.InfiniteTimeSpan;
        using var earlier = clock.CreateTimer(_ => earlierCallbacks++, null, unscheduled, unscheduled);
        using (clock.CreateTimer(_ => { }, null, Limit, unscheduled))
        {
            Assert.True(clock.IsScheduled);
        }

        Assert.True(earlier.Change(Limit, unscheduled));
        Assert.True(clock.IsScheduled);
        clock.Advance(Limit);

        Assert.Equal(1, earlierCallbacks);
        Assert.False(clock.IsScheduled);
    }

    [Fact]
    public void RearmingAnInactiveTimerCannotDisplaceTheActiveDeadline()
    {
        var clock = new ManualDeadlineClock();
        var inactiveCallbacks = 0;
        var activeCallbacks = 0;
        var unscheduled = global::System.Threading.Timeout.InfiniteTimeSpan;
        using var inactive = clock.CreateTimer(_ => inactiveCallbacks++, null, unscheduled, unscheduled);
        using var active = clock.CreateTimer(_ => activeCallbacks++, null, Limit, unscheduled);

        Assert.Throws<InvalidOperationException>(() => inactive.Change(Limit, unscheduled));
        inactive.Dispose();
        Assert.True(clock.IsScheduled);
        clock.Advance(Limit);

        Assert.Equal(1, activeCallbacks);
        Assert.Equal(0, inactiveCallbacks);
        Assert.False(clock.IsScheduled);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void TheDeadlineRequiresAPositiveLimit(int seconds)
    {
        var limit = TimeSpan.FromSeconds(seconds);

        var failure = Assert.Throws<ArgumentOutOfRangeException>(
            () => new RequestDeadline(limit, new ManualDeadlineClock(), CancellationToken.None));

        Assert.Equal("limit", failure.ParamName);
    }
}
