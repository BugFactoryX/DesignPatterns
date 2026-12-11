namespace DesignPatterns.Console.Patterns.Behavioral.Command;

public sealed class AppendTextCommand(TextBuffer buffer, string text) : IEditorCommand
{
    private int? _start;

    public void Execute()
    {
        if (_start.HasValue)
        {
            throw new InvalidOperationException("Undo the command before executing it again.");
        }

        var start = buffer.Text.Length;
        buffer.Append(text);
        _start = start;
    }

    public void Undo()
    {
        var start = _start ?? throw new InvalidOperationException("Execute the command before undoing it.");
        buffer.RemoveAppendedText(start, text);
        _start = null;
    }
}
