namespace DesignPatterns.Console.Patterns.Behavioral.TemplateMethod;

public abstract class DocumentProcessor
{
    public string Process(string source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        var normalized = source.Trim().ReplaceLineEndings("\n");
        var content = ExtractContent(normalized);
        return $"Processed document: {content}";
    }

    protected abstract string ExtractContent(string normalized);
}
