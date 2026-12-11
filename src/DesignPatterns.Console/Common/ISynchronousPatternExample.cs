namespace DesignPatterns.Console.Common;

public interface ISynchronousPatternExample : IPatternExample
{
    void Run(Action<string> writeLine);

    Task IPatternExample.RunAsync(Action<string> writeLine, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Run(writeLine);
        return Task.CompletedTask;
    }
}
