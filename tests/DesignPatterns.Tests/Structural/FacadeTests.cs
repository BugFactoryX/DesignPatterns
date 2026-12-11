namespace DesignPatterns.Tests.Structural;

public sealed class FacadeTests
{
    [Fact]
    public void StartMoviePreparesTheDevicesAndStartsPlayback()
    {
        var projector = new Projector();
        var sound = new SoundSystem();
        var player = new MoviePlayer();
        var theater = new HomeTheater(projector, sound, player);

        theater.StartMovie("Matinee");

        Assert.True(projector.IsOn);
        Assert.Equal("HDMI", projector.Input);
        Assert.True(sound.IsOn);
        Assert.Equal(25, sound.Volume);
        Assert.Equal("Matinee", player.NowPlaying);
    }

    [Fact]
    public void EndMovieStopsPlaybackAndTurnsOffBothDevices()
    {
        var projector = new Projector();
        var sound = new SoundSystem();
        var player = new MoviePlayer();
        var theater = new HomeTheater(projector, sound, player);
        theater.StartMovie("Matinee");

        theater.EndMovie();

        Assert.False(projector.IsOn);
        Assert.False(sound.IsOn);
        Assert.Null(player.NowPlaying);
    }

    [Fact]
    public void BadMovieTitleLeavesTheSubsystemsOff()
    {
        var projector = new Projector();
        var sound = new SoundSystem();
        var player = new MoviePlayer();
        var theater = new HomeTheater(projector, sound, player);

        Assert.Throws<ArgumentException>(() => theater.StartMovie(" "));
        Assert.False(projector.IsOn);
        Assert.False(sound.IsOn);
        Assert.Null(player.NowPlaying);
    }
}
