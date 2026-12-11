namespace DesignPatterns.Console.Patterns.Behavioral.Visitor;

public sealed record DigitalProduct(decimal Price) : ICartItem
{
    public void Accept(ICartVisitor visitor) => visitor.Visit(this);
}
