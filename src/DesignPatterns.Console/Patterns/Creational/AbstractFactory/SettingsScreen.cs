namespace DesignPatterns.Console.Patterns.Creational.AbstractFactory;

public sealed class SettingsScreen(IUiFactory factory)
{
    public IReadOnlyList<string> Render()
    {
        var button = factory.CreateButton();
        var checkbox = factory.CreateCheckbox();
        return [button.Render(), checkbox.Render()];
    }
}
