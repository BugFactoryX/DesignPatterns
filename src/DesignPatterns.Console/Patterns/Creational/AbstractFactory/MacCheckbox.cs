namespace DesignPatterns.Console.Patterns.Creational.AbstractFactory;

public sealed class MacCheckbox : ICheckbox
{
    public string Render() => "macOS checkbox";
}
