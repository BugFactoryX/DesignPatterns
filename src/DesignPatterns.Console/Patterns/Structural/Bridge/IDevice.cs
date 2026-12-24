namespace DesignPatterns.Console.Patterns.Structural.Bridge;

public interface IDevice
{
    const int MinimumVolume = 0;
    const int MaximumVolume = 100;

    bool IsPoweredOn { get; }

    int Volume { get; }

    void TurnOn();

    void TurnOff();

    void SetVolume(int volume);

    internal static int ClampVolume(int volume) => Math.Clamp(volume, MinimumVolume, MaximumVolume);
}
