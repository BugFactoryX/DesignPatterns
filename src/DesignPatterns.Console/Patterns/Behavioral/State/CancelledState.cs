namespace DesignPatterns.Console.Patterns.Behavioral.State;

public sealed class CancelledState : OrderState
{
    public override OrderStatus Status => OrderStatus.Cancelled;
}
