namespace DesignPatterns.Console.Patterns.Application.UnitOfWork;

public sealed class OrderStore(int availableUnits)
{
    private StoreState _state = new(
        availableUnits >= 0 ? availableUnits : throw new ArgumentOutOfRangeException(nameof(availableUnits)), []);

    public int AvailableUnits => _state.AvailableUnits;

    public IReadOnlyList<StockOrder> Orders => _state.Orders;

    internal bool TryCommit(IReadOnlyList<StockOrder> pendingOrders)
    {
        var nextOrders = new List<StockOrder>(_state.Orders);
        var nextStock = _state.AvailableUnits;
        foreach (var order in pendingOrders)
        {
            if (order.Quantity > nextStock || nextOrders.Exists(existing => existing.Number == order.Number))
            {
                return false;
            }

            nextOrders.Add(order);
            nextStock -= order.Quantity;
        }

        _state = new StoreState(nextStock, nextOrders.AsReadOnly());
        return true;
    }

    private sealed record StoreState(int AvailableUnits, IReadOnlyList<StockOrder> Orders);
}
