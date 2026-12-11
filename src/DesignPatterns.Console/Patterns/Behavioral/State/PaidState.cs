namespace DesignPatterns.Console.Patterns.Behavioral.State;

public sealed class PaidState : OrderState
{
    public override OrderStatus Status => OrderStatus.Paid;

    public override OrderState Ship() => new ShippedState();
}
