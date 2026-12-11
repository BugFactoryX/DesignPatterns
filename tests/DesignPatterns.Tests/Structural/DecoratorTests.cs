namespace DesignPatterns.Tests.Structural;

public sealed class DecoratorTests
{
    [Fact]
    public void StackedDecoratorsComposeDescriptionAndCost()
    {
        ICoffee espresso = new Espresso();

        ICoffee customized = new Syrup(new Milk(espresso));

        Assert.Equal("Espresso + milk + syrup", customized.Description);
        Assert.Equal(2.90m, customized.Cost);
        Assert.Equal(2.00m, espresso.Cost);
    }

    [Fact]
    public void DecoratorsCanBeAppliedIndependently()
    {
        ICoffee espresso = new Espresso();

        ICoffee customized = new Syrup(espresso);

        Assert.Equal("Espresso + syrup", customized.Description);
        Assert.Equal(2.40m, customized.Cost);
    }
}
