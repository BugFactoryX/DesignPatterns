namespace DesignPatterns.Console.Patterns.Structural.Facade;

public sealed class MoviePlayer
{
    public string? NowPlaying { get; private set; }

    public void Play(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        NowPlaying = title;
    }

    public void Stop() => NowPlaying = null;
}
