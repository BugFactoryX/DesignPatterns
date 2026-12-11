namespace DesignPatterns.Console.Patterns.Structural.Proxy;

public sealed class ImageProxy(Func<IImage> loadImage) : IImage
{
    private readonly Lazy<IImage> _image = new(loadImage);

    public string Display() => _image.Value.Display();
}
