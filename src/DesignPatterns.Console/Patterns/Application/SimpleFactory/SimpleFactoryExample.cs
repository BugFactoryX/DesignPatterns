namespace DesignPatterns.Console.Patterns.Application.SimpleFactory;

public sealed class SimpleFactoryExample : ISynchronousPatternExample
{
    public string Name => "Simple Factory";

    public string Description => "Chooses a receipt formatter in one place.";

    public string Scenario => "Receipt formatting";

    public PatternCategory Category => PatternCategory.Application;

    public void Run(Action<string> writeLine)
    {
        const string orderNumber = "A-100";
        const decimal total = 42.50m;

        foreach (var format in Enum.GetValues<ReceiptFormat>())
        {
            var formatter = ReceiptFormatterFactory.Create(format);
            writeLine(formatter.Format(orderNumber, total));
        }
    }
}
