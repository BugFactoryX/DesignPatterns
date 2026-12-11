namespace DesignPatterns.Console.Presentation;

public sealed class MainMenu(PatternRegistry registry, IAnsiConsole console, PatternRenderer renderer)
{
    private const string PromptTitle = "What would you like to learn?";
    private const int CategoryIndentation = 3;

    private readonly PatternMenu _patternMenu = new(registry, console, renderer);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var categories = registry.All.GroupBy(example => example.Category).OrderBy(group => group.Key).ToArray();
        var sections = categories.GroupBy(category =>
            category.Key is PatternCategory.Creational or PatternCategory.Structural or PatternCategory.Behavioral
                ? "Classic Design Patterns"
                : "Modern Design Patterns").ToArray();
        renderer.WriteHeading("Design Patterns");
        console.WriteLine("Run a small C# example and see how the objects work together.");
        console.MarkupLine($"[grey].NET 10 / {registry.All.Count} patterns / {categories.Length} categories[/]");
        console.WriteLine();

        MenuOption[] actions =
        [
            new($"All Design Patterns ({registry.All.Count})", MenuAction.Browse),
            new(PatternRenderer.ComparisonTitle, MenuAction.Compare),
            new("Run All Examples", MenuAction.RunAll),
            new("About", MenuAction.About),
            new("Exit", MenuAction.Exit)
        ];
        var prompt = new SelectionPrompt<MenuOption>()
            .Mode(SelectionMode.Leaf)
            .PageSize(categories.Length + sections.Length + actions.Length)
            .UseConverter(option => option.Label);
        foreach (var section in sections)
        {
            var choices = section.Select(category =>
            {
                var name = category.Key;
                var label = $"{PatternRenderer.CategoryLabel(name)} Patterns ({category.Count()})";
                return new MenuOption(renderer.MenuLabel(label, PatternRenderer.CategoryDescription(name), CategoryIndentation),
                    MenuAction.Browse, name);
            });
            prompt.AddChoiceGroup(new MenuOption($"[bold]{section.Key}[/]", MenuAction.Heading), choices);
        }

        prompt.AddChoices(actions);

        var promptTitle = PromptTitle;
        while (true)
        {
            var choice = await console.PromptAsync(prompt.Title(promptTitle), cancellationToken);

            promptTitle = PromptTitle;
            switch (choice.Action)
            {
                case MenuAction.Browse:
                    await _patternMenu.BrowseAsync(choice.Category, cancellationToken);
                    break;
                case MenuAction.Compare:
                    await renderer.ShowComparisonAsync(cancellationToken);
                    break;
                case MenuAction.RunAll:
                    if (!await renderer.RunAllAsync(registry.All, cancellationToken))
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
            Explore {registry.All.Count} classic and modern design patterns through interactive examples.
            Built with C#, .NET 10, and Spectre.Console. Tested with xUnit.
            The guides use Markdown and Mermaid.
            MIT License
            https://github.com/BugFactoryX/DesignPatterns
            """)).Header("About").Border(BoxBorder.Rounded));
    }

    private enum MenuAction
    {
        Heading,
        Browse,
        Compare,
        RunAll,
        About,
        Exit
    }

    private sealed record MenuOption(string Label, MenuAction Action, PatternCategory? Category = null);
}
