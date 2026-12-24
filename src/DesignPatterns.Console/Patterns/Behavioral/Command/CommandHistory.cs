namespace DesignPatterns.Console.Patterns.Behavioral.Command;

public sealed class CommandHistory
{
    private readonly Stack<IEditorCommand> _commands = new();
    private bool _isExecuting;

    public void Execute(IEditorCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        BeginOperation();
        try
        {
            command.Execute();
            _commands.Push(command);
        }
        finally
        {
            _isExecuting = false;
        }
    }

    public bool Undo()
    {
        BeginOperation();
        try
        {
            if (!_commands.TryPeek(out var command))
            {
                return false;
            }

            command.Undo();
            _commands.Pop();
            return true;
        }
        finally
        {
            _isExecuting = false;
        }
    }

    private void BeginOperation()
    {
        if (_isExecuting)
        {
            throw new InvalidOperationException("The command history cannot run a nested operation.");
        }

        _isExecuting = true;
    }
}
