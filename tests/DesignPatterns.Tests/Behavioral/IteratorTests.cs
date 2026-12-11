namespace DesignPatterns.Tests.Behavioral;

public sealed class IteratorTests
{
    [Fact]
    public void ForeachVisitsTracksInOriginalOrder()
    {
        var playlist = new Playlist(["Intro", "Theme", "Finale"]);

        var tracks = playlist.ToArray();

        Assert.Equal(["Intro", "Theme", "Finale"], tracks);
    }

    [Fact]
    public void SeparateIteratorsHaveIndependentCursors()
    {
        var playlist = new Playlist(["Intro", "Theme"]);
        using var first = playlist.GetEnumerator();
        using var second = playlist.GetEnumerator();

        var firstAdvancedTwice = first.MoveNext() && first.MoveNext();
        var secondAdvancedOnce = second.MoveNext();

        Assert.True(firstAdvancedTwice);
        Assert.True(secondAdvancedOnce);
        Assert.Equal("Theme", first.Current);
        Assert.Equal("Intro", second.Current);
    }

    [Fact]
    public void CurrentRequiresAnIteratorPositionedOnATrack()
    {
        var playlist = new Playlist(["Intro"]);
        using var iterator = playlist.GetEnumerator();

        Assert.Throws<InvalidOperationException>(() => iterator.Current);
        Assert.True(iterator.MoveNext());
        Assert.False(iterator.MoveNext());
        Assert.False(iterator.MoveNext());
        Assert.Throws<InvalidOperationException>(() => iterator.Current);
    }
}
