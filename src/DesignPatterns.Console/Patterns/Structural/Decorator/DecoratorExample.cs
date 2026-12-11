namespace DesignPatterns.Console.Patterns.Structural.Decorator;

public sealed class DecoratorExample : ISynchronousPatternExample
{
    public string Name => "Decorator";

    public string Description => "Adds coffee options by wrapping a drink through the same component interface.";

    public PatternCategory Category => PatternCategory.Structural;

    public string Scenario => "Coffee customization";

    public void Run(Action<string> writeLine)
    {
        ICoffee espresso = new Espresso();
        ICoffee customized = new Syrup(new Milk(espresso));

        writeLine(FormattableString.Invariant($"{espresso.Description}: {espresso.Cost:0.00} EUR"));
        writeLine(FormattableString.Invariant($"{customized.Description}: {customized.Cost:0.00} EUR"));
    }
}
