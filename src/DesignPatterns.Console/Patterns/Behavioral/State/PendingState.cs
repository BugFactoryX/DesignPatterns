namespace DesignPatterns.Console.Patterns.Behavioral.State;

public sealed class PendingState : OrderState
{
    public override OrderStatus Status => OrderStatus.Pending;

    public override OrderState Pay() => new PaidState();

    public override OrderState Cancel() => new CancelledState();
}
