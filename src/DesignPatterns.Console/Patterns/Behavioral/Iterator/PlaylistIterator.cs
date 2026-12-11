namespace DesignPatterns.Console.Patterns.Behavioral.Iterator;

public sealed class PlaylistIterator(IReadOnlyList<string> tracks) : IEnumerator<string>
{
    private const int BeforeFirstTrack = -1;

    private int _index = BeforeFirstTrack;

    public string Current => _index >= 0 && _index < tracks.Count
        ? tracks[_index]
        : throw new InvalidOperationException("The iterator is outside the playlist.");

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        if (_index < tracks.Count)
        {
            _index++;
        }

        return _index < tracks.Count;
    }

    public void Reset() => _index = BeforeFirstTrack;

    public void Dispose()
    {
        // The iterator owns no resources.
    }
}
