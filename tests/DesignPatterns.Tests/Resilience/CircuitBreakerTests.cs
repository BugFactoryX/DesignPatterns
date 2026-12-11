namespace DesignPatterns.Tests.Resilience;

public sealed class CircuitBreakerTests
{
    [Fact]
    public void TwoFailuresOpenTheCircuitAndOneSuccessfulProbeClosesIt()
    {
        var now = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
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
        var now = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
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

    [Fact]
    public void AnUnexpectedProbeExceptionPropagatesAndReopensTheCircuit()
    {
        var now = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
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
    public void AClosedCircuitSuccessResetsTheConsecutiveFailureCount()
    {
        var breaker = new CircuitBreaker(2, TimeSpan.FromSeconds(30), () => new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero));
        Assert.Equal(CircuitOutcome.Failed, breaker.Execute(() => false));
        Assert.Equal(CircuitOutcome.Succeeded, breaker.Execute(() => true));

        var nextFailure = breaker.Execute(() => false);

        Assert.Equal(CircuitOutcome.Failed, nextFailure);
        Assert.Equal(CircuitState.Closed, breaker.State);
    }
}
