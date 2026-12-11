namespace DesignPatterns.Console.Patterns.Behavioral.Iterator;

public sealed class Playlist(IEnumerable<string> tracks) : IEnumerable<string>
{
    private readonly string[] _tracks = tracks.ToArray();

    public IEnumerator<string> GetEnumerator() => new PlaylistIterator(_tracks);

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
