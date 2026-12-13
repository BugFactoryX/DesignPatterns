namespace DesignPatterns.Console.Patterns.Behavioral.Memento;

public sealed class Editor
{
    public string Text { get; private set; } = "";

    public int Cursor { get; private set; }

    public void ReplaceText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        Text = text;
        Cursor = text.Length;
    }

    public void MoveCursorTo(int position)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(position);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(position, Text.Length);
        Cursor = position;
    }

    public IEditorMemento Save() => new Snapshot(this, Text, Cursor);

    public void Restore(IEditorMemento memento)
    {
        if (memento is not Snapshot snapshot || !ReferenceEquals(snapshot.Owner, this))
        {
            throw new ArgumentException("The snapshot belongs to a different editor.", nameof(memento));
        }

        Text = snapshot.Text;
        Cursor = snapshot.Cursor;
    }

    private sealed record Snapshot(Editor Owner, string Text, int Cursor) : IEditorMemento
    {
        public override string ToString() => nameof(Snapshot);
    }
}
