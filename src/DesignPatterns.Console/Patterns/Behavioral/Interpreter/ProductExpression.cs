namespace DesignPatterns.Console.Patterns.Behavioral.Interpreter;

public sealed class ProductExpression(IExpression left, IExpression right) : IExpression
{
    public int Evaluate() => checked(left.Evaluate() * right.Evaluate());
}
