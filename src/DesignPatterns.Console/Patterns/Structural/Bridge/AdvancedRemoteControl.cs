namespace DesignPatterns.Console.Patterns.Structural.Bridge;

public sealed class AdvancedRemoteControl(IDevice device) : RemoteControl(device)
{
    public void Mute() => Device.SetVolume(IDevice.MinimumVolume);
}
