namespace DesignPatterns.Console.Common;

public interface IPatternExample
{
    string Name { get; }

    string Description { get; }

    string Scenario { get; }

    PatternCategory Category { get; }

    Task RunAsync(Action<string> writeLine, CancellationToken cancellationToken);
}
