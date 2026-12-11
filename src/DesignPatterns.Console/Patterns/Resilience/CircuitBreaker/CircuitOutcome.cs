namespace DesignPatterns.Console.Patterns.Resilience.CircuitBreaker;

public enum CircuitOutcome
{
    Succeeded,
    Failed,
    Blocked
}
