namespace DesignPatterns.Console.Patterns.Structural.Facade;

public sealed class FacadeExample : ISynchronousPatternExample
{
    public string Name => "Facade";

    public string Description => "Coordinates home theater devices through a small task-oriented interface.";

    public PatternCategory Category => PatternCategory.Structural;

    public string Scenario => "Starting and stopping a home theater";

    public void Run(Action<string> writeLine)
    {
        var projector = new Projector();
        var sound = new SoundSystem();
        var player = new MoviePlayer();
        var theater = new HomeTheater(projector, sound, player);

        theater.StartMovie("The Design Patterns Show");
        writeLine($"Playing: {player.NowPlaying}");
        writeLine($"Projector input: {projector.Input}, sound volume: {sound.Volume}");

        theater.EndMovie();
        writeLine($"Projector on: {projector.IsOn}, sound on: {sound.IsOn}, playing: {player.NowPlaying ?? "none"}");
    }
}
