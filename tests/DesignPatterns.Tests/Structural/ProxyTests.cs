namespace DesignPatterns.Tests.Structural;

public sealed class ProxyTests
{
    [Fact]
    public void ProxyDefersAndReusesImageCreation()
    {
        var loads = 0;
        IImage image = new ImageProxy(() =>
        {
            loads++;
            return new BitmapImage("Mountain", "pixels");
        });

        Assert.Equal(0, loads);

        var firstDisplay = image.Display();
        var secondDisplay = image.Display();

        Assert.Equal("Mountain: pixels", firstDisplay);
        Assert.Equal(firstDisplay, secondDisplay);
        Assert.Equal(1, loads);
    }
}
