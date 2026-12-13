namespace DesignPatterns.Console.Patterns.Integration.TransactionalOutbox;

public sealed class OrderOutboxStore(Action? beforeCommit = null)
{
    private StoreState _state = new([], []);
    private bool _isCommitting;

    public IReadOnlyList<OutboxOrder> Orders => _state.Orders;

    public IReadOnlyList<OrderPlaced> PendingMessages => _state.Entries
        .Where(entry => !entry.Published)
        .Select(entry => entry.Message)
        .ToArray();

    public void SaveOrder(OutboxOrder order, int messageId)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order.Number);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(messageId);
        ArgumentException.ThrowIfNullOrWhiteSpace(order.Destination);
        if (_state.Orders.Any(current => current.Number == order.Number) ||
            _state.Entries.Any(entry => entry.Message.MessageId == messageId))
        {
            throw new InvalidOperationException("Order numbers and message IDs must be unique.");
        }

        var orders = new List<OutboxOrder>(_state.Orders) { order };
        var message = new OrderPlaced(messageId, order.Number, order.Destination);
        var entries = new List<OutboxEntry>(_state.Entries) { new(message, Published: false) };
        Commit(new StoreState(orders.AsReadOnly(), entries.AsReadOnly()));
    }

    internal void MarkPublished(int messageId)
    {
        var entries = new List<OutboxEntry>(_state.Entries);
        var index = entries.FindIndex(entry => entry.Message.MessageId == messageId);
        if (index < 0)
        {
            throw new InvalidOperationException("The outbox message was not found.");
        }

        entries[index] = entries[index] with { Published = true };
        Commit(new StoreState(_state.Orders, entries.AsReadOnly()));
    }

    private void Commit(StoreState next)
    {
        if (_isCommitting)
        {
            throw new InvalidOperationException("The outbox cannot be modified during its commit callback.");
        }

        _isCommitting = true;
        try
        {
            beforeCommit?.Invoke();
            _state = next;
        }
        finally
        {
            _isCommitting = false;
        }
    }

    private sealed record OutboxEntry(OrderPlaced Message, bool Published);

    private sealed record StoreState(IReadOnlyList<OutboxOrder> Orders, IReadOnlyList<OutboxEntry> Entries);
}
