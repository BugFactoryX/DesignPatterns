namespace DesignPatterns.Console.Patterns.Behavioral.Visitor;

public sealed class VisitorExample : ISynchronousPatternExample
{
    public string Name => "Visitor";

    public string Description => "Adds cart calculations through double dispatch across distinct item types.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Shopping cart calculations";

    public void Run(Action<string> writeLine)
    {
        ICartItem[] cart = [new PhysicalProduct(45m, 1.2m), new DigitalProduct(20m)];
        var total = new CartTotalVisitor();
        var fulfillment = new FulfillmentVisitor();

        foreach (var item in cart)
        {
            item.Accept(total);
            item.Accept(fulfillment);
        }

        writeLine(FormattableString.Invariant($"Cart total with digital discount: {total.Total:0.00} EUR"));
        writeLine(FormattableString.Invariant($"Shipping weight: {fulfillment.ShippingWeightKg:0.0} kg"));
        writeLine($"Downloads: {fulfillment.Downloads}");
    }
}
