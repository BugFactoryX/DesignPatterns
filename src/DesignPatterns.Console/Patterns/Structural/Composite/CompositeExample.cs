namespace DesignPatterns.Console.Patterns.Structural.Composite;

public sealed class CompositeExample : ISynchronousPatternExample
{
    public string Name => "Composite";

    public string Description => "Treats files and directories uniformly in a recursive hierarchy.";

    public PatternCategory Category => PatternCategory.Structural;

    public string Scenario => "File and directory sizes";

    public void Run(Action<string> writeLine)
    {
        var notes = new FileItem("notes.txt", 120);
        var docs = new DirectoryItem("docs", notes, new FileItem("guide.txt", 80));
        IFileSystemItem workspace = new DirectoryItem("workspace", docs, new FileItem("app.txt", 300));

        foreach (var item in new IFileSystemItem[] { notes, docs, workspace })
        {
            writeLine($"{item.Name}: {item.SizeInBytes} bytes");
        }
    }
}
