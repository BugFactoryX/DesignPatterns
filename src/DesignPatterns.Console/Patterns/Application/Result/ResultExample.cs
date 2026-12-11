namespace DesignPatterns.Console.Patterns.Application.Result;

public sealed class ResultExample : ISynchronousPatternExample
{
    public string Name => "Result";

    public string Description => "Reports an accepted order or a business reason for rejection.";

    public string Scenario => "Placing an order with limited stock";

    public PatternCategory Category => PatternCategory.Application;

    public void Run(Action<string> writeLine)
    {
        var stock = new OrderStock(5);
        int[] quantities = [2, 0, 4];

        foreach (var quantity in quantities)
        {
            var result = stock.PlaceOrder(quantity);
            if (result.AcceptedQuantity is { } acceptedQuantity)
            {
                writeLine($"Accepted {acceptedQuantity} unit(s).");
                continue;
            }

            var message = result.Rejection switch
            {
                OrderRejection.NonPositiveQuantity => "quantity must be positive",
                OrderRejection.InsufficientStock => "insufficient stock",
                _ => throw new InvalidOperationException("The order result is missing a rejection reason.")
            };
            writeLine($"Rejected {quantity} unit(s): {message}.");
        }

        writeLine($"Stock remaining: {stock.AvailableUnits}");
    }
}
