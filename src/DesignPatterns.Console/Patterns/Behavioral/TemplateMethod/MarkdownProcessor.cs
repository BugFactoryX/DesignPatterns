namespace DesignPatterns.Console.Patterns.Behavioral.TemplateMethod;

public sealed class MarkdownProcessor : DocumentProcessor
{
    private const string HeadingPrefix = "# ";

    protected override string ExtractContent(string normalized)
    {
        var lineEnd = normalized.IndexOf('\n');
        var firstLine = lineEnd < 0 ? normalized : normalized[..lineEnd];
        return firstLine.StartsWith(HeadingPrefix, StringComparison.Ordinal)
            ? firstLine[HeadingPrefix.Length..]
            : firstLine;
    }
}
