namespace DesignPatterns.Console.Patterns.Structural.Facade;

public sealed class HomeTheater(Projector projector, SoundSystem sound, MoviePlayer player)
{
    private const string MovieInput = "HDMI";
    private const int MovieVolume = 25;

    public void StartMovie(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        projector.TurnOn();
        projector.SelectInput(MovieInput);
        sound.TurnOn();
        sound.SetVolume(MovieVolume);
        player.Play(title);
    }

    public void EndMovie()
    {
        player.Stop();
        sound.TurnOff();
        projector.TurnOff();
    }
}
