namespace DesignPatterns.Tests.Creational;

public sealed class PrototypeTests
{
    [Fact]
    public void CloneCopiesExistingContentIntoASeparateDocument()
    {
        var draft = new Document("Draft", ["Introduction"]);

        var clone = draft.Clone();

        Assert.NotSame(draft, clone);
        Assert.Equal(draft.Title, clone.Title);
        Assert.Equal(["Introduction"], clone.Paragraphs);
    }

    [Fact]
    public void EditsToEitherDocumentStayLocal()
    {
        var draft = new Document("Draft", ["Introduction"]);
        var clone = draft.Clone();

        clone.AddParagraph("Clone only");
        draft.AddParagraph("Original only");

        Assert.Equal(["Introduction", "Original only"], draft.Paragraphs);
        Assert.Equal(["Introduction", "Clone only"], clone.Paragraphs);
    }
}
