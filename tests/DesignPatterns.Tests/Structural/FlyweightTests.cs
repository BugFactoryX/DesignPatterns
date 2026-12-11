// The flyweight model and Spectre.Console both declare Tree.
using Tree = DesignPatterns.Console.Patterns.Structural.Flyweight.Tree;

namespace DesignPatterns.Tests.Structural;

public sealed class FlyweightTests
{
    [Fact]
    public void SameIntrinsicStateReusesOneObjectAcrossPositions()
    {
        var factory = new TreeTypeFactory();

        var left = new Tree(1, 2, factory.GetTreeType("Oak", "green"));
        var right = new Tree(4, 6, factory.GetTreeType("Oak", "green"));

        Assert.Same(left.Type, right.Type);
        Assert.NotEqual(left.X, right.X);
        Assert.NotEqual(left.Y, right.Y);
    }

    [Fact]
    public void ColorParticipatesInTheSharedTypeKey()
    {
        var factory = new TreeTypeFactory();

        var green = factory.GetTreeType("Oak", "green");
        var amber = factory.GetTreeType("Oak", "amber");

        Assert.NotSame(green, amber);
        Assert.Equal("amber", amber.Color);
    }
}
