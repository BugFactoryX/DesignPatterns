namespace DesignPatterns.Console.Patterns.Behavioral.Memento;

public sealed class EditorHistory(Editor editor)
{
    private readonly Stack<IEditorMemento> _snapshots = new();

    public void Save() => _snapshots.Push(editor.Save());

    public bool RestoreLatest()
    {
        if (!_snapshots.TryPeek(out var snapshot))
        {
            return false;
        }

        editor.Restore(snapshot);
        _snapshots.Pop();
        return true;
    }
}
