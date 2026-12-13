namespace DesignPatterns.Console.Patterns.Integration.TransactionalInbox;

public sealed class FulfillmentInbox(int availableUnits, Action? beforeCommit = null)
{
    private InboxState _state = new(
        availableUnits >= 0 ? availableUnits : throw new ArgumentOutOfRangeException(nameof(availableUnits)), []);
    private bool _isCommitting;

    public int AvailableUnits => _state.AvailableUnits;

    public int ProcessedMessages => _state.MessageIds.Count;

    public InboxOutcome Process(FulfillmentMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(message.MessageId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(message.Quantity);
        if (_state.MessageIds.Contains(message.MessageId))
        {
            return InboxOutcome.Duplicate;
        }

        if (message.Quantity > _state.AvailableUnits)
        {
            return InboxOutcome.InsufficientStock;
        }

        EnsureCanModifyState();
        var messageIds = new List<int>(_state.MessageIds) { message.MessageId };
        var next = new InboxState(_state.AvailableUnits - message.Quantity, messageIds.AsReadOnly());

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

        return InboxOutcome.Applied;
    }

    public void Restock(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        EnsureCanModifyState();
        _state = _state with { AvailableUnits = checked(_state.AvailableUnits + quantity) };
    }

    private void EnsureCanModifyState()
    {
        if (_isCommitting)
        {
            throw new InvalidOperationException("The inbox cannot be modified during its commit callback.");
        }
    }

    private sealed record InboxState(int AvailableUnits, IReadOnlyList<int> MessageIds);
}
