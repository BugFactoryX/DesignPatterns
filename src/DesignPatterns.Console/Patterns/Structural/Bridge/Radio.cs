namespace DesignPatterns.Console.Patterns.Structural.Bridge;

public sealed class Radio : IDevice
{
    private const int DefaultVolume = 15;

    public bool IsPoweredOn { get; private set; }

    public int Volume { get; private set; } = DefaultVolume;

    public void TurnOn() => IsPoweredOn = true;

    public void TurnOff() => IsPoweredOn = false;

    public void SetVolume(int volume) => Volume = Math.Clamp(volume, IDevice.MinimumVolume, IDevice.MaximumVolume);
}
