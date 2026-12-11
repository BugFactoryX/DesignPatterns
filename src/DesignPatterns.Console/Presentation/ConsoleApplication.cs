namespace DesignPatterns.Console.Presentation;

public sealed class ConsoleApplication(PatternRegistry registry, IAnsiConsole console)
{
    private const string ListOption = "--list";
    private const string RunOption = "--run";
    private const string RunAllOption = "--run-all";
    private const string HelpOption = "--help";

    private readonly PatternRenderer _renderer = new(console);

    public async Task<int> RunAsync(string[] args, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        switch (args)
        {
            case []:
                return (int)await RunInteractiveAsync(cancellationToken);
            case [ListOption]:
                _renderer.List(registry.All);
                return (int)ExitCode.Success;
            case [RunOption, var name]:
                return (int)await RunPatternAsync(name, cancellationToken);
            case [RunOption]:
                return (int)InvalidArguments($"Provide a pattern name after {RunOption}. Use {ListOption} to see the available names.");
            case [RunAllOption]:
                return (int)(await _renderer.RunAllAsync(registry.All, cancellationToken)
                    ? ExitCode.Success : ExitCode.ExampleFailed);
            case [HelpOption]:
                ShowHelp();
                return (int)ExitCode.Success;
            default:
                return (int)InvalidArguments($"Invalid arguments. Use {HelpOption} for usage.");
        }
    }

    private async Task<ExitCode> RunInteractiveAsync(CancellationToken cancellationToken)
    {
        var terminal = console.Profile.Capabilities;
        if (!terminal.Interactive || !terminal.Ansi)
        {
            return InvalidArguments($"An interactive terminal with ANSI support is required for the menu. Use {HelpOption} for CLI commands.");
        }

        await new MainMenu(registry, console, _renderer).RunAsync(cancellationToken);
        return ExitCode.Success;
    }

    private async Task<ExitCode> RunPatternAsync(string name, CancellationToken cancellationToken)
    {
        var example = registry.Find(name.Trim());
        if (example is null)
        {
            return InvalidArguments($"Unknown pattern '{name}'. Use {ListOption} to see the available names.");
        }

        return await _renderer.RunAsync(example, cancellationToken) ? ExitCode.Success : ExitCode.ExampleFailed;
    }

    private void ShowHelp()
    {
        console.Write(new Text($"""
            DesignPatterns

            Start with no arguments to open the interactive menu.
            {ListOption,-15} List the available patterns.
            {RunOption + " <name>",-15} Run one example. Quote names containing spaces.
            {RunAllOption,-15} Run all examples and show the summary.
            {HelpOption,-15} Show this help.
            """));
        console.WriteLine();
    }

    private ExitCode InvalidArguments(string message)
    {
        console.MarkupLine($"[red]{Markup.Escape(message)}[/]");
        return ExitCode.InvalidInvocation;
    }

    private enum ExitCode
    {
        Success = 0,
        ExampleFailed = 1,
        InvalidInvocation = 2
    }
}
