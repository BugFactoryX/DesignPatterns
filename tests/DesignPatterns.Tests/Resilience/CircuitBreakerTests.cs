namespace DesignPatterns.Tests.Resilience;

public sealed class CircuitBreakerTests
{
    private static readonly DateTimeOffset StartTime = new(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void TwoFailuresOpenTheCircuitAndOneSuccessfulProbeClosesIt()
    {
        var now = StartTime;
        var cooldown = TimeSpan.FromSeconds(30);
        var breaker = new CircuitBreaker(2, cooldown, () => now);
        var attemptedWhileOpen = false;
        var observedProbeState = CircuitState.Closed;

        var first = breaker.Execute(() => false);
        var afterFirst = breaker.State;
        var second = breaker.Execute(() => false);
        var afterSecond = breaker.State;
        var blocked = breaker.Execute(() => attemptedWhileOpen = true);
        now += cooldown;
        var probe = breaker.Execute(() =>
        {
            observedProbeState = breaker.State;
            return true;
        });

        Assert.Equal(CircuitOutcome.Failed, first);
        Assert.Equal(CircuitState.Closed, afterFirst);
        Assert.Equal(CircuitOutcome.Failed, second);
        Assert.Equal(CircuitState.Open, afterSecond);
        Assert.Equal(CircuitOutcome.Blocked, blocked);
        Assert.False(attemptedWhileOpen);
        Assert.Equal(CircuitState.HalfOpen, observedProbeState);
        Assert.Equal(CircuitOutcome.Succeeded, probe);
        Assert.Equal(CircuitState.Closed, breaker.State);
    }

    [Fact]
    public void AFailedProbeRestartsTheCooldownAndDoesNotAllowAnotherProbeInsideIt()
    {
        var now = StartTime;
        var cooldown = TimeSpan.FromSeconds(30);
        var breaker = new CircuitBreaker(1, cooldown, () => now);
        Assert.Equal(CircuitOutcome.Failed, breaker.Execute(() => false));
        now += cooldown;
        var nestedOutcome = CircuitOutcome.Succeeded;

        var probe = breaker.Execute(() =>
        {
            nestedOutcome = breaker.Execute(() => true);
            return false;
        });
        var duringNextCooldown = breaker.Execute(() => true);

        Assert.Equal(CircuitOutcome.Blocked, nestedOutcome);
        Assert.Equal(CircuitOutcome.Failed, probe);
        Assert.Equal(CircuitState.Open, breaker.State);
        Assert.Equal(CircuitOutcome.Blocked, duringNextCooldown);
    }

    [Theory]
    [InlineData(CircuitState.Open)]
    [InlineData(CircuitState.HalfOpen)]
    public void CompetingCallsCannotEnterDuringRecovery(CircuitState contentionState)
    {
        var now = StartTime;
        var cooldown = TimeSpan.FromSeconds(30);
        var clockReads = 0;
        Action? duringClockRead = null;
        var breaker = new CircuitBreaker(1, cooldown, () =>
        {
            if (Interlocked.Increment(ref clockReads) == 2)
            {
                duringClockRead?.Invoke();
            }

            return now;
        });
        Assert.Equal(CircuitOutcome.Failed, breaker.Execute(() => false));
        now += cooldown;
        var outcomes = new CircuitOutcome[8];
        if (contentionState == CircuitState.Open)
        {
            duringClockRead = AttemptCompetingCalls;
        }

        var probe = breaker.Execute(() =>
        {
            Assert.Equal(CircuitState.HalfOpen, breaker.State);
            if (contentionState == CircuitState.HalfOpen)
            {
                AttemptCompetingCalls();
            }

            return true;
        });

        Assert.Equal(2, clockReads);
        Assert.All(outcomes, outcome => Assert.Equal(CircuitOutcome.Blocked, outcome));
        Assert.Equal(CircuitOutcome.Succeeded, probe);
        Assert.Equal(CircuitState.Closed, breaker.State);
        Assert.Equal(CircuitOutcome.Succeeded, breaker.Execute(() => true));

        void AttemptCompetingCalls()
        {
            Assert.Equal(contentionState, breaker.State);
            var calls = Parallel.For(0, outcomes.Length, index =>
                outcomes[index] = breaker.Execute(() => throw new InvalidOperationException("Unexpected competing operation.")));
            Assert.True(calls.IsCompleted);
        }
    }

    [Fact]
    public void AnUnexpectedProbeExceptionPropagatesAndReopensTheCircuit()
    {
        var now = StartTime;
        var cooldown = TimeSpan.FromSeconds(30);
        var breaker = new CircuitBreaker(1, cooldown, () => now);
        Assert.Equal(CircuitOutcome.Failed, breaker.Execute(() => false));
        now += cooldown;
        var original = new InvalidOperationException("Bad quote response.");

        var error = Assert.Throws<InvalidOperationException>(() => breaker.Execute(() => throw original));

        Assert.Same(original, error);
        Assert.Equal(CircuitState.Open, breaker.State);
        Assert.Equal(CircuitOutcome.Blocked, breaker.Execute(() => true));
    }

    [Fact]
    public void ThrowingProbePreservesItsExceptionAndWaitsForAFullCooldownAfterClockRecovery()
    {
        var now = StartTime;
        var cooldown = TimeSpan.FromSeconds(30);
        var probeFailure = new InvalidOperationException("Bad quote response.");
        var clockFailure = new InvalidOperationException("Clock unavailable.");
        var clockUnavailable = false;
        var recoveryCalls = 0;
        var breaker = new CircuitBreaker(1, cooldown, () => clockUnavailable ? throw clockFailure : now);
        Assert.Equal(CircuitOutcome.Failed, breaker.Execute(() => false));
        now += cooldown;

        var error = Assert.Throws<InvalidOperationException>(() => breaker.Execute(ThrowFromProbe));

        Assert.Same(probeFailure, error);
        var stackTrace = error.StackTrace;
        Assert.NotNull(stackTrace);
        Assert.Contains(nameof(ThrowFromProbe), stackTrace);
        Assert.Equal(CircuitState.Open, breaker.State);

        Assert.Same(clockFailure, Assert.Throws<InvalidOperationException>(() => breaker.Execute(Recover)));
        now += cooldown;
        Assert.Same(clockFailure, Assert.Throws<InvalidOperationException>(() => breaker.Execute(Recover)));
        Assert.Equal(CircuitState.Open, breaker.State);

        clockUnavailable = false;
        Assert.Equal(CircuitOutcome.Blocked, breaker.Execute(Recover));
        now += cooldown - TimeSpan.FromTicks(1);
        Assert.Equal(CircuitOutcome.Blocked, breaker.Execute(Recover));
        Assert.Equal(0, recoveryCalls);

        now += TimeSpan.FromTicks(1);
        Assert.Equal(CircuitOutcome.Succeeded, breaker.Execute(Recover));
        Assert.Equal(1, recoveryCalls);
        Assert.Equal(CircuitState.Closed, breaker.State);

        bool ThrowFromProbe()
        {
            clockUnavailable = true;
            throw probeFailure;
        }

        bool Recover()
        {
            Assert.Equal(CircuitState.HalfOpen, breaker.State);
            recoveryCalls++;
            return true;
        }
    }

    [Theory]
    [InlineData(CircuitState.Closed)]
    [InlineData(CircuitState.HalfOpen)]
    public void ClockFailureWhenOpeningAfterAFalseResultAllowsRecovery(CircuitState attemptState)
    {
        var now = StartTime;
        var cooldown = TimeSpan.FromSeconds(30);
        var clockFailure = new InvalidOperationException("Clock unavailable.");
        var clockUnavailable = false;
        var breaker = new CircuitBreaker(1, cooldown, () => clockUnavailable ? throw clockFailure : now);
        if (attemptState == CircuitState.HalfOpen)
        {
            Assert.Equal(CircuitOutcome.Failed, breaker.Execute(() => false));
            now += cooldown;
        }

        var error = Assert.Throws<InvalidOperationException>(() => breaker.Execute(() =>
        {
            Assert.Equal(attemptState, breaker.State);
            clockUnavailable = true;
            return false;
        }));

        Assert.Same(clockFailure, error);
        Assert.Equal(CircuitState.Open, breaker.State);

        now += cooldown;
        clockUnavailable = false;
        Assert.Equal(CircuitOutcome.Blocked, breaker.Execute(() => true));
        now += cooldown;
        Assert.Equal(CircuitOutcome.Failed, breaker.Execute(() => false));
        Assert.Equal(CircuitState.Open, breaker.State);
        Assert.Equal(CircuitOutcome.Blocked, breaker.Execute(() => true));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    public void ClosedCircuitBlocksNestedCallsWithoutCountingThem(int failureLimit, bool outerSucceeds)
    {
        var breaker = new CircuitBreaker(failureLimit, TimeSpan.FromSeconds(30), () => StartTime);
        CircuitOutcome? nestedOutcome = null;
        CircuitState? stateAfterNestedAttempt = null;
        var nestedOperationRan = false;

        var outcome = breaker.Execute(() =>
        {
            nestedOutcome = breaker.Execute(() =>
            {
                nestedOperationRan = true;
                return false;
            });
            stateAfterNestedAttempt = breaker.State;
            return outerSucceeds;
        });

        Assert.Equal(outerSucceeds ? CircuitOutcome.Succeeded : CircuitOutcome.Failed, outcome);
        Assert.Equal(CircuitState.Closed, stateAfterNestedAttempt);
        Assert.Equal(CircuitOutcome.Blocked, nestedOutcome);
        Assert.False(nestedOperationRan);
        Assert.Equal(CircuitState.Closed, breaker.State);
        Assert.Equal(CircuitOutcome.Failed, breaker.Execute(() => false));
        Assert.Equal(CircuitState.Open, breaker.State);
    }

    [Fact]
    public void ClosedCircuitRemainsAvailableAfterAnOperationThrows()
    {
        var breaker = new CircuitBreaker(1, TimeSpan.FromSeconds(30), () => StartTime);
        var original = new InvalidOperationException("Quote processing failed.");

        var failure = Assert.Throws<InvalidOperationException>(() => breaker.Execute(() => throw original));

        Assert.Same(original, failure);
        Assert.Equal(CircuitState.Closed, breaker.State);
        Assert.Equal(CircuitOutcome.Succeeded, breaker.Execute(() => true));
    }

    [Fact]
    public void NestedCallOnAnotherCircuitBreakerRunsIndependently()
    {
        var cooldown = TimeSpan.FromSeconds(30);
        var first = new CircuitBreaker(1, cooldown, () => StartTime);
        var second = new CircuitBreaker(1, cooldown, () => StartTime);
        CircuitOutcome? nestedOutcome = null;

        var outcome = first.Execute(() =>
        {
            nestedOutcome = second.Execute(() => false);
            return true;
        });

        Assert.Equal(CircuitOutcome.Succeeded, outcome);
        Assert.Equal(CircuitState.Closed, first.State);
        Assert.Equal(CircuitOutcome.Failed, nestedOutcome);
        Assert.Equal(CircuitState.Open, second.State);
    }

    [Fact]
    public void AClosedCircuitSuccessResetsTheConsecutiveFailureCount()
    {
        var breaker = new CircuitBreaker(2, TimeSpan.FromSeconds(30), () => StartTime);
        Assert.Equal(CircuitOutcome.Failed, breaker.Execute(() => false));
        Assert.Equal(CircuitOutcome.Succeeded, breaker.Execute(() => true));

        var nextFailure = breaker.Execute(() => false);

        Assert.Equal(CircuitOutcome.Failed, nextFailure);
        Assert.Equal(CircuitState.Closed, breaker.State);
    }
}
