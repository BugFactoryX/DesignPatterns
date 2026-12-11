namespace DesignPatterns.Console.Patterns.Application.Repository;

public sealed class OrderDispatch(IOrderRepository orders)
{
    public DispatchOrder? MarkReady(int orderNumber)
    {
        if (orders.Find(orderNumber) is not { } order)
        {
            return null;
        }

        var readyOrder = order with { ReadyToShip = true };
        orders.Save(readyOrder);
        return readyOrder;
    }
}
