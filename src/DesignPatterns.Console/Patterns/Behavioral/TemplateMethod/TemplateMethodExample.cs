namespace DesignPatterns.Console.Patterns.Behavioral.TemplateMethod;

public sealed class TemplateMethodExample : ISynchronousPatternExample
{
    public string Name => "Template Method";

    public string Description => "Keeps document processing in a fixed order while subclasses supply a format-specific step.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Document processing workflow";

    public void Run(Action<string> writeLine)
    {
        DocumentProcessor plainText = new PlainTextProcessor();
        DocumentProcessor markdown = new MarkdownProcessor();

        writeLine(plainText.Process("  Plain text\r\ncontinues.  "));
        writeLine(markdown.Process("  # Release Notes\nBody text.  "));
    }
}
