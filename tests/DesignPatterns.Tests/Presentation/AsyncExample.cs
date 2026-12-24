namespace DesignPatterns.Tests.Presentation;

internal sealed class AsyncExample(Func<CancellationToken, Task> run) : IPatternExample
{
    public string Name => "Async Example";

    public string Description => "Runs a scripted asynchronous operation.";

    public string Scenario => "Controlled asynchronous execution";

    public PatternCategory Category => PatternCategory.Resilience;

    public CancellationToken ObservedToken { get; private set; }

    public Task RunAsync(Action<string> writeLine, CancellationToken cancellationToken)
    {
        ObservedToken = cancellationToken;
        return run(cancellationToken);
    }
}
