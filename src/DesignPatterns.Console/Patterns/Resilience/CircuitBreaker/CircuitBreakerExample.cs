namespace DesignPatterns.Console.Patterns.Resilience.CircuitBreaker;

public sealed class CircuitBreakerExample : ISynchronousPatternExample
{
    public string Name => "Circuit Breaker";

    public string Description => "Pauses failing calls and tests recovery with one probe.";

    public string Scenario => "Protecting shipping quote requests";

    public PatternCategory Category => PatternCategory.Resilience;

    public void Run(Action<string> writeLine)
    {
        var now = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var cooldown = TimeSpan.FromSeconds(30);
        var breaker = new CircuitBreaker(2, cooldown, () => now);

        writeLine($"First quote: {breaker.Execute(() => false)}, circuit {breaker.State}");
        writeLine($"Second quote: {breaker.Execute(() => false)}, circuit {breaker.State}");
        writeLine($"During cooldown: {breaker.Execute(() => true)}, circuit {breaker.State}");

        now += cooldown;
        var probe = breaker.Execute(() =>
        {
            writeLine($"Recovery probe: circuit {breaker.State}");
            return true;
        });
        writeLine($"Probe result: {probe}, circuit {breaker.State}");
    }
}
