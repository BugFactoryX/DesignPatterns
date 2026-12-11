namespace DesignPatterns.Console.Patterns.Behavioral.Command;

public sealed class CommandExample : ISynchronousPatternExample
{
    public string Name => "Command";

    public string Description => "Represents editor actions as objects that can be executed and undone.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Undoable text edits";

    public void Run(Action<string> writeLine)
    {
        var buffer = new TextBuffer();
        var history = new CommandHistory();
        history.Execute(new AppendTextCommand(buffer, "Hello"));
        history.Execute(new AppendTextCommand(buffer, ", patterns!"));

        writeLine($"After two commands: {buffer.Text}");
        if (!history.Undo())
        {
            throw new InvalidOperationException("No command was available to undo.");
        }

        writeLine($"After undo: {buffer.Text}");
    }
}
