namespace DesignPatterns.Console.Patterns.Creational.AbstractFactory;

public sealed class AbstractFactoryExample : ISynchronousPatternExample
{
    public string Name => "Abstract Factory";

    public string Description => "Creates related products through a family-specific factory.";

    public PatternCategory Category => PatternCategory.Creational;

    public string Scenario => "Cross-platform settings screen";

    public void Run(Action<string> writeLine)
    {
        var windows = new SettingsScreen(new WindowsUiFactory());
        var mac = new SettingsScreen(new MacUiFactory());

        writeLine(string.Join(" | ", windows.Render()));
        writeLine(string.Join(" | ", mac.Render()));
    }
}
