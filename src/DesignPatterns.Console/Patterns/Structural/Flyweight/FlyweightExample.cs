namespace DesignPatterns.Console.Patterns.Structural.Flyweight;

public sealed class FlyweightExample : ISynchronousPatternExample
{
    public string Name => "Flyweight";

    public string Description => "Shares immutable tree types while each tree stores its own position.";

    public PatternCategory Category => PatternCategory.Structural;

    public string Scenario => "Shared tree types in a forest";

    public void Run(Action<string> writeLine)
    {
        var types = new TreeTypeFactory();
        Tree[] forest =
        [
            new Tree(1, 2, types.GetTreeType("Oak", "green")),
            new Tree(4, 6, types.GetTreeType("Oak", "green")),
            new Tree(8, 3, types.GetTreeType("Pine", "dark green"))
        ];

        foreach (var tree in forest)
        {
            writeLine($"{tree.Type.Species} at ({tree.X}, {tree.Y}), {tree.Type.Color}");
        }

        writeLine($"Oaks share a type: {ReferenceEquals(forest[0].Type, forest[1].Type)}");
    }
}
