namespace DesignPatterns.Console.Patterns.Integration.TransactionalOutbox;

public sealed record OrderPlaced(int MessageId, int OrderNumber, string Destination);
