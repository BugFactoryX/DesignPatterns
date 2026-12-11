namespace DesignPatterns.Console.Patterns.Resilience.Retry;

public sealed class TransientStockException(string message) : Exception(message);
