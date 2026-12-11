namespace DesignPatterns.Console.Patterns.Application.Repository;

public sealed class RepositoryExample : ISynchronousPatternExample
{
    public string Name => "Repository";

    public string Description => "Keeps order dispatch separate from how orders are stored.";

    public string Scenario => "Preparing an order for dispatch";

    public PatternCategory Category => PatternCategory.Application;

    public void Run(Action<string> writeLine)
    {
        var orders = new InMemoryOrderRepository();
        orders.Save(new DispatchOrder(101, "Budapest"));
        var dispatch = new OrderDispatch(orders);

        if (dispatch.MarkReady(101) is { } ready)
        {
            writeLine($"Order {ready.Number} is ready for {ready.Destination}.");
            writeLine($"Stored as ready: {orders.Find(ready.Number)?.ReadyToShip}");
        }

        var missing = dispatch.MarkReady(404);
        writeLine(missing is null ? "Order 404 was not found." : $"Order {missing.Number} was found.");
    }
}
