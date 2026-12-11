namespace DesignPatterns.Console.Patterns.Behavioral.Command;

public interface IEditorCommand
{
    void Execute();

    void Undo();
}
