namespace DesignPatterns.Console.Patterns.Structural.Proxy;

public sealed class BitmapImage(string name, string pixels) : IImage
{
    public string Display() => $"{name}: {pixels}";
}
