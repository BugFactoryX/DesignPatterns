namespace DesignPatterns.Console.Patterns.Integration.TransactionalInbox;

public sealed class TransactionalInboxExample : ISynchronousPatternExample
{
    public string Name => "Transactional Inbox";

    public string Description => "Applies a fulfillment event once by committing stock and its message ID together.";

    public string Scenario => "Handling a repeated fulfillment message";

    public PatternCategory Category => PatternCategory.Integration;

    public void Run(Action<string> writeLine)
    {
        var inbox = new FulfillmentInbox(availableUnits: 2);
        var message = new FulfillmentMessage(9001, 3);

        var first = inbox.Process(message);
        writeLine($"Delivery {message.MessageId}: {first}. Stock {inbox.AvailableUnits}, processed {inbox.ProcessedMessages}.");

        inbox.Restock(2);
        var retried = inbox.Process(message);
        writeLine($"Retry {message.MessageId}: {retried}. Stock {inbox.AvailableUnits}, processed {inbox.ProcessedMessages}.");

        var duplicate = inbox.Process(message);
        writeLine($"Redelivery {message.MessageId}: {duplicate}. Stock {inbox.AvailableUnits}, processed {inbox.ProcessedMessages}.");
    }
}
