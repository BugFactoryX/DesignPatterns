namespace DesignPatterns.Console.Patterns.Behavioral.State;

public sealed class Order
{
    private OrderState _state = new PendingState();

    public OrderStatus Status => _state.Status;

    public void Pay() => _state = _state.Pay();

    public void Ship() => _state = _state.Ship();

    public void Cancel() => _state = _state.Cancel();
}
