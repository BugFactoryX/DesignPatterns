namespace DesignPatterns.Console.Patterns.Resilience.CircuitBreaker;

public enum CircuitState
{
    Closed,
    Open,
    HalfOpen
}
