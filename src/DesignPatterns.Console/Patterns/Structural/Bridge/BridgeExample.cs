namespace DesignPatterns.Console.Patterns.Structural.Bridge;

public sealed class BridgeExample : ISynchronousPatternExample
{
    public string Name => "Bridge";

    public string Description => "Lets remote controls and devices vary independently through a shared device contract.";

    public PatternCategory Category => PatternCategory.Structural;

    public string Scenario => "Remote controls for a television and a radio";

    public void Run(Action<string> writeLine)
    {
        var television = new Television();
        var televisionRemote = new RemoteControl(television);
        televisionRemote.TogglePower();
        televisionRemote.VolumeUp();

        var radio = new Radio();
        var radioRemote = new AdvancedRemoteControl(radio);
        radioRemote.TogglePower();
        radioRemote.Mute();

        writeLine($"Television powered on: {television.IsPoweredOn}, volume: {television.Volume}");
        writeLine($"Radio powered on: {radio.IsPoweredOn}, volume: {radio.Volume}");
    }
}
