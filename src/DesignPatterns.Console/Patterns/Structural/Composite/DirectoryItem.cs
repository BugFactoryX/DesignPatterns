namespace DesignPatterns.Console.Patterns.Structural.Composite;

public sealed class DirectoryItem(string name, params IFileSystemItem[] children) : IFileSystemItem
{
    public string Name { get; } = name;

    public IReadOnlyList<IFileSystemItem> Children { get; } = Array.AsReadOnly(children.ToArray());

    public int SizeInBytes => Children.Sum(child => child.SizeInBytes);
}
