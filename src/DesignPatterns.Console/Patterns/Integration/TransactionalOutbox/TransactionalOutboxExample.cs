namespace DesignPatterns.Console.Patterns.Integration.TransactionalOutbox;

public sealed class TransactionalOutboxExample : ISynchronousPatternExample
{
    public string Name => "Transactional Outbox";

    public string Description => "Commits an order with its outgoing event and retries publication separately.";

    public string Scenario => "Saving an order and publishing its event";

    public PatternCategory Category => PatternCategory.Integration;

    public void Run(Action<string> writeLine)
    {
        var failNextCommit = true;
        var store = new OrderOutboxStore(() =>
        {
            if (failNextCommit)
            {
                failNextCommit = false;
                throw new InvalidOperationException("Storage commit failed.");
            }
        });
        var order = new OutboxOrder(101, "Budapest");
        const int messageId = 9001;

        try
        {
            store.SaveOrder(order, messageId);
        }
        catch (InvalidOperationException exception)
        {
            writeLine($"First save: {exception.Message} Orders {store.Orders.Count}, pending {store.PendingMessages.Count}.");
        }

        store.SaveOrder(order, messageId);
        writeLine($"Saved order {order.Number} with pending event {messageId}.");

        var brokerAvailable = false;
        var accepted = 0;
        var relay = new OutboxRelay(store, message =>
        {
            if (!brokerAvailable)
            {
                throw new InvalidOperationException("Simulated broker unavailable.");
            }

            accepted++;
            writeLine($"Simulated broker accepted event {message.MessageId} for order {message.OrderNumber}.");
        });

        TryPublish(relay, store, writeLine);

        brokerAvailable = true;
        failNextCommit = true;
        TryPublish(relay, store, writeLine);

        relay.PublishPending();
        writeLine($"Pending after retry: {store.PendingMessages.Count}. Broker accepted {accepted} copies.");
    }

    private static void TryPublish(OutboxRelay relay, OrderOutboxStore store, Action<string> writeLine)
    {
        try
        {
            relay.PublishPending();
        }
        catch (InvalidOperationException exception)
        {
            writeLine($"Relay interrupted: {exception.Message} Pending {store.PendingMessages.Count}.");
        }
    }
}
