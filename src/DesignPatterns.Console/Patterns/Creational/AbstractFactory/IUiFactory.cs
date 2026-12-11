namespace DesignPatterns.Console.Patterns.Creational.AbstractFactory;

public interface IUiFactory
{
    IButton CreateButton();

    ICheckbox CreateCheckbox();
}
