namespace DesignPatterns.Console.Patterns.Structural.Proxy;

public sealed class ProxyExample : ISynchronousPatternExample
{
    public string Name => "Proxy";

    public string Description => "Uses an image stand-in to defer loading until the first display.";

    public PatternCategory Category => PatternCategory.Structural;

    public string Scenario => "Lazy-loaded image";

    public void Run(Action<string> writeLine)
    {
        var loads = 0;
        IImage image = new ImageProxy(() =>
        {
            loads++;
            return new BitmapImage("Mountain", "/\\_/\\");
        });

        writeLine($"Loads before display: {loads}");
        writeLine(image.Display());
        writeLine(image.Display());
        writeLine($"Loads after two displays: {loads}");
    }
}
