namespace DesignPatterns.Console.Patterns.Resilience.Timeout;

public sealed class TimeoutExample : IPatternExample
{
    private static readonly TimeSpan QuoteLimit = TimeSpan.FromSeconds(5);

    public string Name => "Timeout";

    public string Description => "Stops waiting for a slow response and distinguishes cancellation from a missed deadline.";

    public string Scenario => "Waiting for a shipping quote";

    public PatternCategory Category => PatternCategory.Resilience;

    public async Task RunAsync(Action<string> writeLine, CancellationToken cancellationToken)
    {
        var clock = new ManualDeadlineClock();
        using (var deadline = new RequestDeadline(QuoteLimit, clock, cancellationToken))
        {
            var quote = await deadline.WaitAsync(Task.FromResult(24m));
            writeLine(string.Create(CultureInfo.InvariantCulture, $"On-time quote: {quote:0.00} EUR."));
        }

        await ShowLateResponseAsync(clock, writeLine, cancellationToken);
        await ShowCallerCancellationAsync(clock, writeLine, cancellationToken);
    }

    private static async Task ShowLateResponseAsync(ManualDeadlineClock clock, Action<string> writeLine,
        CancellationToken cancellationToken)
    {
        using var deadline = new RequestDeadline(QuoteLimit, clock, cancellationToken);
        var response = new TaskCompletionSource<decimal>(TaskCreationOptions.RunContinuationsAsynchronously);
        var wait = deadline.WaitAsync(response.Task);
        clock.Advance(QuoteLimit);

        decimal lateQuote;
        try
        {
            var quote = await wait;
            writeLine(string.Create(CultureInfo.InvariantCulture, $"Quote before deadline: {quote:0.00} EUR."));
        }
        catch (TimeoutException)
        {
            writeLine("Deadline elapsed. The caller stopped waiting.");
            writeLine($"Uncooperative service still pending: {!response.Task.IsCompleted}");
        }
        finally
        {
            response.SetResult(31m);
            lateQuote = await response.Task;
        }

        writeLine(string.Create(CultureInfo.InvariantCulture, $"Late service result observed: {lateQuote:0.00} EUR."));
    }

    private static async Task ShowCallerCancellationAsync(ManualDeadlineClock clock, Action<string> writeLine,
        CancellationToken cancellationToken)
    {
        using var caller = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        using var deadline = new RequestDeadline(QuoteLimit, clock, caller.Token);
        var response = new TaskCompletionSource<decimal>(TaskCreationOptions.RunContinuationsAsynchronously);
        var requestToken = deadline.RequestToken;
        using var registration = requestToken.Register(() => response.SetCanceled(requestToken));
        var wait = deadline.WaitAsync(response.Task);

        await caller.CancelAsync();

        try
        {
            var quote = await wait;
            writeLine(string.Create(CultureInfo.InvariantCulture, $"Quote before cancellation: {quote:0.00} EUR."));
        }
        catch (OperationCanceledException exception) when (exception.CancellationToken == caller.Token)
        {
            cancellationToken.ThrowIfCancellationRequested();
            writeLine("Caller cancellation was reported separately from timeout.");
            writeLine($"Cooperative service cancelled: {response.Task.IsCanceled}");
        }
    }
}
