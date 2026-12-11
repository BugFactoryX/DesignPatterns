namespace DesignPatterns.Console.Presentation;

public sealed class MainMenu(PatternRegistry registry, IAnsiConsole console, PatternRenderer renderer)
{
    private const string PromptTitle = "What would you like to learn?";

    private readonly PatternMenu _patternMenu = new(registry, console, renderer);

    public void Run()
    {
        var categories = Enum.GetValues<PatternCategory>();
        renderer.WriteHeading("Design Patterns");
        console.WriteLine("Run a small C# example and see how the objects work together.");
        console.MarkupLine($"[grey].NET 10 / {registry.All.Count} patterns / {categories.Length} categories[/]");
        console.WriteLine();

        var options = new List<MenuOption>();
        foreach (var category in categories)
        {
            var count = registry.GetByCategory(category).Count;
            var label = $"{PatternRenderer.CategoryLabel(category)} Patterns ({count})";
            options.Add(new MenuOption(renderer.MenuLabel(label, PatternRenderer.CategoryDescription(category)), MenuAction.Browse, category));
        }

        options.Add(new MenuOption($"All Design Patterns ({registry.All.Count})", MenuAction.Browse));
        options.Add(new MenuOption(PatternRenderer.ComparisonTitle, MenuAction.Compare));
        options.Add(new MenuOption("Run All Examples", MenuAction.RunAll));
        options.Add(new MenuOption("About", MenuAction.About));
        options.Add(new MenuOption("Exit", MenuAction.Exit));

        var promptTitle = PromptTitle;
        while (true)
        {
            var choice = console.Prompt(new SelectionPrompt<MenuOption>()
                .Title(promptTitle)
                .PageSize(options.Count)
                .UseConverter(option => option.Label)
                .AddChoices(options));

            promptTitle = PromptTitle;
            switch (choice.Action)
            {
                case MenuAction.Browse:
                    _patternMenu.Browse(choice.Category);
                    break;
                case MenuAction.Compare:
                    renderer.ShowComparison();
                    break;
                case MenuAction.RunAll:
                    if (!renderer.RunAll(registry.All))
                    {
                        promptTitle = $"[red]One or more examples failed.[/] {PromptTitle}";
                    }

                    break;
                case MenuAction.About:
                    ShowAbout();
                    break;
                case MenuAction.Exit:
                    return;
            }
        }
    }

    private void ShowAbout()
    {
        console.Write(new Panel(new Text($"""
            DesignPatterns
            Learn how the {registry.All.Count} Gang of Four patterns work through interactive examples.
            Built with C#, .NET 10, and Spectre.Console. Tested with xUnit.
            The guides use Markdown and Mermaid.
            MIT License
            https://github.com/BugFactoryX/DesignPatterns
            """)).Header("About").Border(BoxBorder.Rounded));
    }

    private enum MenuAction
    {
        Browse,
        Compare,
        RunAll,
        About,
        Exit
    }

    private sealed record MenuOption(string Label, MenuAction Action, PatternCategory? Category = null);
}
