namespace DesignPatterns.Tests.Creational;

public sealed class AbstractFactoryTests
{
    [Fact]
    public void WindowsFactoryCreatesAConsistentWindowsFamily()
    {
        var factory = new WindowsUiFactory();

        var button = factory.CreateButton();
        var checkbox = factory.CreateCheckbox();

        Assert.IsType<WindowsButton>(button);
        Assert.IsType<WindowsCheckbox>(checkbox);
    }

    [Fact]
    public void OneScreenCanRenderDifferentFamilies()
    {
        var windows = new SettingsScreen(new WindowsUiFactory());
        var mac = new SettingsScreen(new MacUiFactory());

        var windowsControls = windows.Render();
        var macControls = mac.Render();

        Assert.Equal(["Windows button", "Windows checkbox"], windowsControls);
        Assert.Equal(["macOS button", "macOS checkbox"], macControls);
    }
}
