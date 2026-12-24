namespace DesignPatterns.Console.Patterns.Behavioral.Command;

public sealed class TextBuffer
{
    public string Text { get; private set; } = "";

    public void Append(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        Text += text;
    }

    public void RemoveAppendedText(int start, string expectedText)
    {
        ArgumentNullException.ThrowIfNull(expectedText);
        if (start < 0 || start > Text.Length || !Text.AsSpan(start).SequenceEqual(expectedText))
        {
            throw new InvalidOperationException("The selected text is no longer at the end of the buffer.");
        }

        Text = Text[..start];
    }
}
