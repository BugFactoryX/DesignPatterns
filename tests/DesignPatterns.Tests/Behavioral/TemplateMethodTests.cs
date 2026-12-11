namespace DesignPatterns.Tests.Behavioral;

public sealed class TemplateMethodTests
{
    [Fact]
    public void PlainTextProcessorNormalizesLineEndingsBeforeFlatteningThem()
    {
        DocumentProcessor processor = new PlainTextProcessor();

        var result = processor.Process("  Plain text\r\ncontinues.  ");

        Assert.Equal("Processed document: Plain text continues.", result);
    }

    [Fact]
    public void MarkdownProcessorReceivesTrimmedInputAndExtractsTheHeading()
    {
        DocumentProcessor processor = new MarkdownProcessor();

        var result = processor.Process("  # Release Notes\nBody text.  ");

        Assert.Equal("Processed document: Release Notes", result);
    }

    [Fact]
    public void WorkflowRejectsWhitespaceBeforeExtraction()
    {
        DocumentProcessor processor = new MarkdownProcessor();

        Assert.Throws<ArgumentException>(() => processor.Process(" \r\n "));
    }
}
