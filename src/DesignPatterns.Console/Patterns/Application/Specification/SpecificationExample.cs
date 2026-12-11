namespace DesignPatterns.Console.Patterns.Application.Specification;

public sealed class SpecificationExample : ISynchronousPatternExample
{
    public string Name => "Specification";

    public string Description => "Combines reusable rules for selecting orders.";

    public string Scenario => "Finding paid orders for a shipping region";

    public PatternCategory Category => PatternCategory.Application;

    public void Run(Action<string> writeLine)
    {
        ShippingOrder[] orders =
        [
            new(101, "Central", IsPaid: true),
            new(102, "Central", IsPaid: false),
            new(103, "North", IsPaid: true)
        ];
        var paid = ShippingSpecification.Paid;
        var central = ShippingSpecification.ForRegion("Central");
        var eligible = paid.And(central);

        writeLine($"Paid orders: {string.Join(", ", orders.Where(paid.IsSatisfiedBy).Select(order => order.Number))}");
        writeLine($"Central orders: {string.Join(", ", orders.Where(central.IsSatisfiedBy).Select(order => order.Number))}");
        writeLine($"Paid central orders: {string.Join(", ", orders.Where(eligible.IsSatisfiedBy).Select(order => order.Number))}");
    }
}
