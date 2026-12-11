namespace DesignPatterns.Console.Patterns.Resilience.Timeout;

public sealed class RequestDeadline : IDisposable
{
    private readonly CancellationToken _callerToken;
    private readonly CancellationTokenSource _deadline;
    private readonly CancellationTokenSource _requestCancellation;

    public RequestDeadline(TimeSpan limit, TimeProvider clock, CancellationToken callerToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(limit, TimeSpan.Zero);
        ArgumentNullException.ThrowIfNull(clock);
        _callerToken = callerToken;
        _deadline = new CancellationTokenSource(limit, clock);
        _requestCancellation = CancellationTokenSource.CreateLinkedTokenSource(callerToken, _deadline.Token);
    }

    public CancellationToken RequestToken => _requestCancellation.Token;

    public async Task<T> WaitAsync<T>(Task<T> request)
    {
        ArgumentNullException.ThrowIfNull(request);
        _callerToken.ThrowIfCancellationRequested();
        var requestToken = RequestToken;

        try
        {
            // Check the deadline before WaitAsync's completed-task fast path.
            requestToken.ThrowIfCancellationRequested();
            return await request.WaitAsync(requestToken);
        }
        catch (OperationCanceledException exception)
            when (exception.CancellationToken == requestToken && requestToken.IsCancellationRequested)
        {
            _callerToken.ThrowIfCancellationRequested();
            throw new TimeoutException("The response deadline elapsed.", exception);
        }
    }

    public void Dispose()
    {
        _requestCancellation.Dispose();
        _deadline.Dispose();
    }
}
