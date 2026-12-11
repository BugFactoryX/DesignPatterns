namespace DesignPatterns.Console.Patterns.Behavioral.State;

public sealed class StateExample : ISynchronousPatternExample
{
    public string Name => "State";

    public string Description => "Delegates order operations to objects that encode the current lifecycle state.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Order lifecycle";

    public void Run(Action<string> writeLine)
    {
        var order = new Order();
        writeLine($"Order: {order.Status}");
        order.Pay();
        writeLine($"Order: {order.Status}");
        order.Ship();
        writeLine($"Order: {order.Status}");

        try
        {
            order.Cancel();
        }
        catch (InvalidOperationException exception)
        {
            writeLine(exception.Message);
        }

        var cancelledOrder = new Order();
        cancelledOrder.Cancel();
        writeLine($"Second order: {cancelledOrder.Status}");
    }
}
