namespace DesignPatterns.Console.Patterns.Behavioral.Visitor;

public sealed record PhysicalProduct(decimal Price, decimal WeightKg) : ICartItem
{
    public void Accept(ICartVisitor visitor) => visitor.Visit(this);
}
