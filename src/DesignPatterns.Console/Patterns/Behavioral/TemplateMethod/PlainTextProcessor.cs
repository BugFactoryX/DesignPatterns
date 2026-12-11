namespace DesignPatterns.Console.Patterns.Behavioral.TemplateMethod;

public sealed class PlainTextProcessor : DocumentProcessor
{
    protected override string ExtractContent(string normalized) => normalized.Replace('\n', ' ');
}
