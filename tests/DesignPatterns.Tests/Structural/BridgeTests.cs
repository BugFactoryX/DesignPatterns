namespace DesignPatterns.Tests.Structural;

public sealed class BridgeTests
{
    [Fact]
    public void BasicRemoteTogglesPowerAndIncreasesVolumeThroughTheDeviceContract()
    {
        var television = new Television();
        var remote = new RemoteControl(television);

        remote.TogglePower();
        remote.VolumeUp();

        Assert.True(television.IsPoweredOn);
        Assert.Equal(40, television.Volume);

        remote.TogglePower();

        Assert.False(television.IsPoweredOn);
    }

    [Fact]
    public void AdvancedRemoteCanMuteEitherDevice()
    {
        IDevice[] devices = [new Television(), new Radio()];

        foreach (var device in devices)
        {
            var remote = new AdvancedRemoteControl(device);
            remote.Mute();
        }

        Assert.All(devices, device => Assert.Equal(0, device.Volume));
    }
}
