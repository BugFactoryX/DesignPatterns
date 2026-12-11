namespace DesignPatterns.Console.Patterns.Behavioral.State;

public sealed class ShippedState : OrderState
{
    public override OrderStatus Status => OrderStatus.Shipped;
}
