namespace DesignPatterns.Console.Patterns.Creational.Prototype;

public sealed class Document
{
    private readonly List<string> _paragraphs;

    public Document(string title, IEnumerable<string> paragraphs)
    {
        Title = title;
        _paragraphs = [.. paragraphs];
        Paragraphs = _paragraphs.AsReadOnly();
    }

    public string Title { get; }

    public IReadOnlyList<string> Paragraphs { get; }

    public void AddParagraph(string paragraph) => _paragraphs.Add(paragraph);

    public Document Clone() => new(Title, _paragraphs);
}
