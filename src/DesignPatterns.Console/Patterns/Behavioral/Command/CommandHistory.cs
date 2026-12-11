namespace DesignPatterns.Console.Patterns.Behavioral.Command;

public sealed class CommandHistory
{
    private readonly Stack<IEditorCommand> _commands = new();

    public void Execute(IEditorCommand command)
    {
        command.Execute();
        _commands.Push(command);
    }

    public bool Undo()
    {
        if (!_commands.TryPeek(out var command))
        {
            return false;
        }

        command.Undo();
        _commands.Pop();
        return true;
    }
}
