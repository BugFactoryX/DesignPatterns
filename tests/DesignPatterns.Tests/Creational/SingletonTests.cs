namespace DesignPatterns.Tests.Creational;

public sealed class SingletonTests
{
    [Fact]
    public void CallersShareTheSameImmutableConfiguration()
    {
        var first = ApplicationConfiguration.Instance;

        var second = ApplicationConfiguration.Instance;

        Assert.Same(first, second);
        Assert.Equal("Dark", first.Theme);
        Assert.Equal(20, first.PageSize);
    }

    [Fact]
    public void ParallelAccessReturnsOneInstance()
    {
        var configurations = new ApplicationConfiguration[32];

        var loopResult = Parallel.For(0, configurations.Length, index => configurations[index] = ApplicationConfiguration.Instance);

        Assert.True(loopResult.IsCompleted);
        Assert.All(configurations, configuration => Assert.Same(configurations[0], configuration));
    }
}
