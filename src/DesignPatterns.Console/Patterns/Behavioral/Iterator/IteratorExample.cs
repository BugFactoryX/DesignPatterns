namespace DesignPatterns.Console.Patterns.Behavioral.Iterator;

public sealed class IteratorExample : ISynchronousPatternExample
{
    public string Name => "Iterator";

    public string Description => "Traverses a playlist through independent cursors that hide the underlying collection.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Custom playlist traversal";

    public void Run(Action<string> writeLine)
    {
        var playlist = new Playlist(["Intro", "Main Theme", "Finale"]);
        foreach (var track in playlist)
        {
            writeLine($"Track: {track}");
        }

        using var restart = playlist.GetEnumerator();
        if (restart.MoveNext())
        {
            writeLine($"First track from a new iterator: {restart.Current}");
        }
    }
}
