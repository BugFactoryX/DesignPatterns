namespace DesignPatterns.Console.Patterns.Behavioral.Visitor;

public interface ICartVisitor
{
    void Visit(PhysicalProduct product);

    void Visit(DigitalProduct product);
}
