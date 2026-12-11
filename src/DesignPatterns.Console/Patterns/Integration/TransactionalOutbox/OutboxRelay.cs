namespace DesignPatterns.Console.Patterns.Integration.TransactionalOutbox;

public sealed class OutboxRelay(OrderOutboxStore store, Action<OrderPlaced> publish)
{
    private readonly OrderOutboxStore _store = store ?? throw new ArgumentNullException(nameof(store));
    private readonly Action<OrderPlaced> _publish = publish ?? throw new ArgumentNullException(nameof(publish));

    public void PublishPending()
    {
        foreach (var message in _store.PendingMessages)
        {
            _publish(message);
            _store.MarkPublished(message.MessageId);
        }
    }
}
