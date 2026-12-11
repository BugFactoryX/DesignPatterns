namespace DesignPatterns.Console.Common;

public interface IPatternExample
{
    string Name { get; }

    string Description { get; }

    string Scenario { get; }

    PatternCategory Category { get; }

    void Run(Action<string> writeLine);
}
