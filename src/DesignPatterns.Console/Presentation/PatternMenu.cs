namespace DesignPatterns.Console.Presentation;

public sealed class PatternMenu(PatternRegistry registry, IAnsiConsole console, PatternRenderer renderer)
{
    private const string BackToMain = "Back to Main Menu";

    public void Browse(PatternCategory? category = null)
    {
        var examples = category is { } selected ? registry.GetByCategory(selected) : registry.All;
        var title = category is { } group
            ? $"{PatternRenderer.CategoryLabel(group)} Patterns\n{PatternRenderer.CategoryDescription(group)}"
            : "All Design Patterns\nBrowse the complete catalog.";
        var choices = examples.Select(example =>
            new PatternChoice(renderer.MenuLabel(Markup.Escape(example.Name), example.Scenario), example)).ToList();
        choices.Add(new PatternChoice(BackToMain, null));

        while (true)
        {
            var choice = console.Prompt(new SelectionPrompt<PatternChoice>()
                .Title($"{title}\nChoose a pattern or go back.")
                .UseConverter(option => option.Label)
                .AddChoices(choices));
            if (choice.Example is null || ShowPattern(choice.Example, category.HasValue) == PatternAction.BackToMain)
            {
                return;
            }
        }
    }

    private PatternAction ShowPattern(IPatternExample example, bool inCategory)
    {
        var title = $"{Markup.Escape(example.Name)} | Choose an action";
        var backLabel = inCategory ? "Back to Category" : "Back to All Patterns";
        var actions = Enum.GetValues<PatternAction>();
        var lastRunSucceeded = true;

        renderer.ShowDetails(example);
        while (true)
        {
            var choice = console.Prompt(new SelectionPrompt<PatternAction>()
                .Title(lastRunSucceeded ? title : $"{title} [red](last run failed)[/]")
                .UseConverter(action => action switch
                {
                    PatternAction.Run => "Run Example",
                    PatternAction.ViewDocumentation => "View Documentation",
                    PatternAction.BackToList => backLabel,
                    PatternAction.BackToMain => BackToMain,
                    _ => throw new ArgumentOutOfRangeException(nameof(action))
                })
                .AddChoices(actions));

            switch (choice)
            {
                case PatternAction.Run:
                    lastRunSucceeded = renderer.Run(example);
                    break;
                case PatternAction.ViewDocumentation:
                    renderer.ShowDocumentation(example);
                    break;
                default:
                    return choice;
            }
        }
    }

    private enum PatternAction
    {
        Run,
        ViewDocumentation,
        BackToList,
        BackToMain
    }

    private sealed record PatternChoice(string Label, IPatternExample? Example);
}
