namespace DesignPatterns.Console.Patterns.Structural.Facade;

public sealed class SoundSystem
{
    private const int MinimumVolume = 0;
    private const int MaximumVolume = 100;

    public bool IsOn { get; private set; }

    public int Volume { get; private set; }

    public void TurnOn() => IsOn = true;

    public void SetVolume(int volume)
    {
        if (!IsOn)
        {
            throw new InvalidOperationException("The sound system is off.");
        }

        Volume = Math.Clamp(volume, MinimumVolume, MaximumVolume);
    }

    public void TurnOff() => IsOn = false;
}
