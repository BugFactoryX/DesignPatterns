namespace DesignPatterns.Console.Patterns.Behavioral.Interpreter;

public sealed class NumberExpression(int value) : IExpression
{
    public int Evaluate() => value;
}
