namespace DesignPatterns.Console.Patterns.Structural.Bridge;

public class RemoteControl(IDevice device)
{
    private const int VolumeStep = 10;

    protected IDevice Device { get; } = device;

    public void TogglePower()
    {
        if (Device.IsPoweredOn)
        {
            Device.TurnOff();
        }
        else
        {
            Device.TurnOn();
        }
    }

    public void VolumeUp() => Device.SetVolume(Device.Volume + VolumeStep);
}
