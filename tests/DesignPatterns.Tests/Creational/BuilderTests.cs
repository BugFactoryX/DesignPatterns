namespace DesignPatterns.Tests.Creational;

public sealed class BuilderTests
{
    [Fact]
    public void BuildCombinesTheSelectedParts()
    {
        var builder = new ComputerBuilder("Workstation CPU")
            .WithMemory(32)
            .WithStorage(1024)
            .WithDedicatedGraphics();

        var computer = builder.Build();

        Assert.Equal(new Computer("Workstation CPU", 32, 1024, true), computer);
    }

    [Fact]
    public void BuildKeepsAnEarlierConfigurationAfterTheBuilderChanges()
    {
        var builder = new ComputerBuilder("Office CPU");
        var original = builder.Build();

        var upgraded = builder.WithMemory(16).Build();

        Assert.Equal(new Computer("Office CPU", 8, 256, false), original);
        Assert.Equal(16, upgraded.MemoryGb);
    }

    [Fact]
    public void MemoryMustBePositive()
    {
        var builder = new ComputerBuilder("Office CPU");

        Assert.Throws<ArgumentOutOfRangeException>(() => builder.WithMemory(0));
    }
}
