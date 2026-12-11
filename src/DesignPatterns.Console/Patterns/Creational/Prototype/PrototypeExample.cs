namespace DesignPatterns.Console.Patterns.Creational.Prototype;

public sealed class PrototypeExample : ISynchronousPatternExample
{
    public string Name => "Prototype";

    public string Description => "Creates a new document by copying an existing document and its paragraphs.";

    public PatternCategory Category => PatternCategory.Creational;

    public string Scenario => "Document cloning";

    public void Run(Action<string> writeLine)
    {
        var draft = new Document("Draft", ["Introduction"]);
        var revised = draft.Clone();
        revised.AddParagraph("Revised conclusion");

        writeLine($"Original: {draft.Title} | {string.Join(", ", draft.Paragraphs)}");
        writeLine($"Clone: {revised.Title} | {string.Join(", ", revised.Paragraphs)}");
    }
}
