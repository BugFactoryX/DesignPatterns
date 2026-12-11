namespace DesignPatterns.Console.Patterns.Structural.Composite;

public interface IFileSystemItem
{
    string Name { get; }

    int SizeInBytes { get; }
}
