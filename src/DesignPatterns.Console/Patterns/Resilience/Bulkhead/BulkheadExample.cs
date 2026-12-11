namespace DesignPatterns.Console.Patterns.Resilience.Bulkhead;

public sealed class BulkheadExample : IPatternExample
{
    public string Name => "Bulkhead";

    public string Description => "Gives inventory and billing separate capacity so either can keep working.";

    public string Scenario => "Isolating inventory and billing requests";

    public PatternCategory Category => PatternCategory.Resilience;

    public async Task RunAsync(Action<string> writeLine, CancellationToken cancellationToken)
    {
        using var inventory = new ServiceBulkhead(capacity: 1);
        using var billing = new ServiceBulkhead(capacity: 1);
        var inventoryFinished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var firstRequest = inventory.TryRunAsync(token =>
        {
            writeLine("Inventory request 1 occupies its slot.");
            return inventoryFinished.Task.WaitAsync(token);
        }, cancellationToken);

        bool firstCompleted;
        try
        {
            var secondAccepted = await inventory.TryRunAsync(_ => Task.CompletedTask, cancellationToken);
            writeLine($"Inventory request 2 admitted: {secondAccepted}");

            var billingAccepted = await billing.TryRunAsync(_ => Task.CompletedTask, cancellationToken);
            writeLine($"Billing completed while inventory was full: {billingAccepted}");
        }
        finally
        {
            inventoryFinished.SetResult();
            firstCompleted = await firstRequest;
        }

        writeLine($"Inventory request 1 completed: {firstCompleted}");
        var retried = await inventory.TryRunAsync(_ => Task.CompletedTask, cancellationToken);
        writeLine($"Inventory request 2 admitted after release: {retried}");
    }
}
