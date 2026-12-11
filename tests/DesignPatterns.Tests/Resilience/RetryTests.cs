namespace DesignPatterns.Tests.Resilience;

public sealed class RetryTests
{
    [Fact]
    public void TransientFailuresRetryOnTheRecordedScheduleUntilSuccess()
    {
        var retry = new RetryPolicy(4);
        var attempts = 0;
        var delays = new List<TimeSpan>();

        var units = retry.Execute(() =>
        {
            attempts++;
            if (attempts <= 2)
            {
                throw new TransientStockException("Temporarily unavailable.");
            }

            return 7;
        }, delays.Add);

        Assert.Equal(7, units);
        Assert.Equal(3, attempts);
        Assert.Equal(new[] { TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2) }, delays);
    }

    [Fact]
    public void ExhaustionPropagatesTheLastFailureWithinTheAttemptLimit()
    {
        var retry = new RetryPolicy(3);
        var attempts = 0;
        var delays = new List<TimeSpan>();
        var finalFailure = new TransientStockException("Still unavailable.");

        var error = Assert.Throws<TransientStockException>(() => retry.Execute<int>(() =>
        {
            attempts++;
            throw attempts == 3 ? finalFailure : new TransientStockException("Unavailable.");
        }, delays.Add));

        Assert.Same(finalFailure, error);
        Assert.Equal(3, attempts);
        Assert.Equal(2, delays.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PermanentFailuresAndCancellationAreNotRetried(bool cancel)
    {
        var retry = new RetryPolicy(3);
        var attempts = 0;
        var delays = new List<TimeSpan>();
        Exception original = cancel ? new OperationCanceledException() : new InvalidOperationException();

        var error = Record.Exception(() => retry.Execute<int>(() =>
        {
            attempts++;
            throw original;
        }, delays.Add));

        Assert.Same(original, error);
        Assert.Equal(1, attempts);
        Assert.Empty(delays);
    }
}
