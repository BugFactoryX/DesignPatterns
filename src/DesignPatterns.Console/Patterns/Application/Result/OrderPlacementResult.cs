namespace DesignPatterns.Console.Patterns.Application.Result;

public sealed class OrderPlacementResult
{
    private OrderPlacementResult(int? acceptedQuantity, OrderRejection? rejection)
    {
        AcceptedQuantity = acceptedQuantity;
        Rejection = rejection;
    }

    public int? AcceptedQuantity { get; }

    public OrderRejection? Rejection { get; }

    internal static OrderPlacementResult Accepted(int quantity) => new(quantity, null);

    internal static OrderPlacementResult Rejected(OrderRejection reason) => new(null, reason);
}
