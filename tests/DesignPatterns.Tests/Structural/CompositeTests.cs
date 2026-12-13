namespace DesignPatterns.Tests.Structural;

public sealed class CompositeTests
{
    [Fact]
    public void DirectoryAggregatesFilesAndNestedDirectories()
    {
        var docs = new DirectoryItem("docs", new FileItem("notes", 120), new FileItem("guide", 80));
        IFileSystemItem root = new DirectoryItem("root", docs, new FileItem("app", 300));

        var size = root.SizeInBytes;

        Assert.Equal(500, size);
    }

    [Fact]
    public void DirectoryReturnsIntMaxValueAtTheAggregateLimit()
    {
        var docs = new DirectoryItem("docs", new FileItem("guide", int.MaxValue - 1));
        IFileSystemItem root = new DirectoryItem("root", docs, new FileItem("app", 1));

        var size = root.SizeInBytes;

        Assert.Equal(int.MaxValue, size);
    }

    [Fact]
    public void DirectoryThrowsWhenValidChildSizesExceedIntMaxValue()
    {
        var docs = new DirectoryItem("docs", new FileItem("guide", int.MaxValue));
        IFileSystemItem root = new DirectoryItem("root", docs, new FileItem("app", 1));

        Assert.Throws<OverflowException>(() => root.SizeInBytes);
    }

    [Fact]
    public void EmptyDirectoryHasZeroSize()
    {
        IFileSystemItem directory = new DirectoryItem("empty");

        var size = directory.SizeInBytes;

        Assert.Equal(0, size);
    }

    [Fact]
    public void DirectoryOwnsItsChildList()
    {
        IFileSystemItem[] children = [new FileItem("original", 10)];
        var directory = new DirectoryItem("root", children);

        children[0] = new FileItem("replacement", 99);

        Assert.Equal(10, directory.SizeInBytes);
        Assert.Equal("original", Assert.Single(directory.Children).Name);
    }
}
