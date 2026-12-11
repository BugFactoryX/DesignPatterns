namespace DesignPatterns.Console.Patterns.Behavioral.Interpreter;

public sealed class InterpreterExample : ISynchronousPatternExample
{
    public string Name => "Interpreter";

    public string Description => "Evaluates arithmetic expressions by giving each syntax node its own rules.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Simple mathematical expressions";

    public void Run(Action<string> writeLine)
    {
        IExpression nestedProduct = new SumExpression(
            new NumberExpression(2),
            new ProductExpression(new NumberExpression(3), new NumberExpression(4)));
        IExpression nestedSum = new ProductExpression(
            new SumExpression(new NumberExpression(2), new NumberExpression(3)),
            new NumberExpression(4));

        writeLine($"2 + (3 * 4) = {nestedProduct.Evaluate()}");
        writeLine($"(2 + 3) * 4 = {nestedSum.Evaluate()}");
    }
}
