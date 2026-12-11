namespace DesignPatterns.Console.Patterns.Resilience.Retry;

public sealed class RetryExample : ISynchronousPatternExample
{
    public string Name => "Retry";

    public string Description => "Retries a transient stock lookup failure within a fixed attempt limit.";

    public string Scenario => "Recovering a stock lookup";

    public PatternCategory Category => PatternCategory.Resilience;

    public void Run(Action<string> writeLine)
    {
        const int transientFailures = 2;
        var retry = new RetryPolicy(maxAttempts: 3);
        var attempts = 0;

        var stock = retry.Execute(() =>
        {
            attempts++;
            if (attempts <= transientFailures)
            {
                writeLine($"Attempt {attempts}: stock service temporarily unavailable.");
                throw new TransientStockException("Stock service temporarily unavailable.");
            }

            writeLine($"Attempt {attempts}: lookup succeeded.");
            return 7;
        }, delay => writeLine(string.Create(CultureInfo.InvariantCulture,
            $"Planned wait: {delay.TotalSeconds:0} s (simulated)")));

        writeLine($"Units in stock: {stock}");
    }
}
