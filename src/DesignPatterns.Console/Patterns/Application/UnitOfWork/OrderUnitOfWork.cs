namespace DesignPatterns.Console.Patterns.Application.UnitOfWork;

public sealed class OrderUnitOfWork(OrderStore store)
{
    private readonly List<StockOrder> _pendingOrders = [];

    public void Stage(StockOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order.Quantity);
        _pendingOrders.Add(order);
    }

    public bool Commit()
    {
        if (!store.TryCommit(_pendingOrders))
        {
            return false;
        }

        _pendingOrders.Clear();
        return true;
    }

    public void Rollback() => _pendingOrders.Clear();
}
