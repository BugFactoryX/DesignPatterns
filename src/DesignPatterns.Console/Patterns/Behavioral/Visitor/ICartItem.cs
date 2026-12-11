namespace DesignPatterns.Console.Patterns.Behavioral.Visitor;

public interface ICartItem
{
    void Accept(ICartVisitor visitor);
}
