namespace DesignPatterns.Console.Patterns.Application.Result;

public sealed class OrderStock(int availableUnits)
{
    public int AvailableUnits { get; private set; } = availableUnits >= 0
        ? availableUnits
        : throw new ArgumentOutOfRangeException(nameof(availableUnits));

    public OrderPlacementResult PlaceOrder(int quantity)
    {
        if (quantity <= 0)
        {
            return OrderPlacementResult.Rejected(OrderRejection.NonPositiveQuantity);
        }

        if (quantity > AvailableUnits)
        {
            return OrderPlacementResult.Rejected(OrderRejection.InsufficientStock);
        }

        AvailableUnits -= quantity;
        return OrderPlacementResult.Accepted(quantity);
    }
}
