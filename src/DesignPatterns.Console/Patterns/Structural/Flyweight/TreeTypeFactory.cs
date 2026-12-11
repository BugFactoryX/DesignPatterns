namespace DesignPatterns.Console.Patterns.Structural.Flyweight;

public sealed class TreeTypeFactory
{
    private readonly Dictionary<TreeTypeKey, TreeType> _types = new();

    public TreeType GetTreeType(string species, string color)
    {
        var key = new TreeTypeKey(species, color);
        if (!_types.TryGetValue(key, out var type))
        {
            type = new TreeType(species, color);
            _types.Add(key, type);
        }

        return type;
    }

    private readonly record struct TreeTypeKey(string Species, string Color);
}
