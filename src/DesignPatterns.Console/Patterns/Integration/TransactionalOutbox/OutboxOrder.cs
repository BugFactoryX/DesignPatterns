namespace DesignPatterns.Console.Patterns.Integration.TransactionalOutbox;

public sealed record OutboxOrder(int Number, string Destination);
