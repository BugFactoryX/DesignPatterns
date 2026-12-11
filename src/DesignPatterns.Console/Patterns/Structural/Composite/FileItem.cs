namespace DesignPatterns.Console.Patterns.Structural.Composite;

public sealed class FileItem : IFileSystemItem
{
    public FileItem(string name, int sizeInBytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sizeInBytes);
        Name = name;
        SizeInBytes = sizeInBytes;
    }

    public string Name { get; }

    public int SizeInBytes { get; }
}
