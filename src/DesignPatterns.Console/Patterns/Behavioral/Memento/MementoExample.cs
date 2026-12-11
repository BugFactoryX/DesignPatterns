namespace DesignPatterns.Console.Patterns.Behavioral.Memento;

public sealed class MementoExample : ISynchronousPatternExample
{
    public string Name => "Memento";

    public string Description => "Captures editor state as an opaque snapshot that can be restored later.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Editor state restoration";

    public void Run(Action<string> writeLine)
    {
        var editor = new Editor();
        var history = new EditorHistory(editor);
        editor.ReplaceText("First draft");
        editor.MoveCursorTo(5);
        history.Save();

        editor.ReplaceText("Rewritten draft");
        writeLine($"Before restore: {editor.Text} (cursor {editor.Cursor})");

        if (!history.RestoreLatest())
        {
            throw new InvalidOperationException("No snapshot was available to restore.");
        }

        writeLine($"After restore: {editor.Text} (cursor {editor.Cursor})");
    }
}
