namespace DesignPatterns.Console.Patterns.Integration.TransactionalInbox;

public sealed record FulfillmentMessage(int MessageId, int Quantity);
