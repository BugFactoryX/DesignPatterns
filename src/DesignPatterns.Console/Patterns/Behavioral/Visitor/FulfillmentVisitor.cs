namespace DesignPatterns.Console.Patterns.Behavioral.Visitor;

public sealed class FulfillmentVisitor : ICartVisitor
{
    public decimal ShippingWeightKg { get; private set; }

    public int Downloads { get; private set; }

    public void Visit(PhysicalProduct product) => ShippingWeightKg += product.WeightKg;

    public void Visit(DigitalProduct product) => Downloads++;
}
