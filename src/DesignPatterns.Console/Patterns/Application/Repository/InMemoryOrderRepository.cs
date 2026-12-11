namespace DesignPatterns.Console.Patterns.Application.Repository;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<DispatchOrder> _orders = [];

    public DispatchOrder? Find(int orderNumber) => _orders.Find(order => order.Number == orderNumber);

    public void Save(DispatchOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        var index = _orders.FindIndex(existing => existing.Number == order.Number);
        if (index >= 0)
        {
            _orders[index] = order;
            return;
        }

        _orders.Add(order);
    }
}
