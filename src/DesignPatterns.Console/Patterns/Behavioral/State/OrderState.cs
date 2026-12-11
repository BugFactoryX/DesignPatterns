namespace DesignPatterns.Console.Patterns.Behavioral.State;

public abstract class OrderState
{
    public abstract OrderStatus Status { get; }

    public virtual OrderState Pay() => Reject("pay");

    public virtual OrderState Ship() => Reject("ship");

    public virtual OrderState Cancel() => Reject("cancel");

    private OrderState Reject(string action)
    {
        throw new InvalidOperationException($"Cannot {action} an order in the {Status} state.");
    }
}
