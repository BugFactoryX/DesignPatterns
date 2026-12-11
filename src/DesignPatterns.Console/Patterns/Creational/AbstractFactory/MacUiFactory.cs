namespace DesignPatterns.Console.Patterns.Creational.AbstractFactory;

public sealed class MacUiFactory : IUiFactory
{
    public IButton CreateButton() => new MacButton();

    public ICheckbox CreateCheckbox() => new MacCheckbox();
}
