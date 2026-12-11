namespace DesignPatterns.Console.Presentation;

public sealed class PatternRenderer(IAnsiConsole console)
{
    internal const string ComparisonTitle = "Compare Patterns";

    private const string PatternDirectory = "Patterns";
    private const string ComparisonDirectory = "Docs";
    private const string PatternGuide = "README.md";
    private const string ComparisonGuide = "PATTERN_COMPARISON.md";

    public static string CategoryLabel(PatternCategory category)
    {
        var color = category switch
        {
            PatternCategory.Creational => "green",
            PatternCategory.Structural => "blue",
            PatternCategory.Behavioral => "magenta",
            _ => "white"
        };

        return $"[{color}]{category}[/]";
    }

    public void List(IEnumerable<IPatternExample> examples)
    {
        var table = new Table().Title("Design Patterns").AddColumns("Pattern", "Category", "Description");
        foreach (var example in examples)
        {
            table.AddRow(new Text(example.Name), new Markup(CategoryLabel(example.Category)), new Text(example.Description));
        }

        console.Write(table);
    }

    public void ShowDetails(IPatternExample example)
    {
        console.Write(new Rule($"{Markup.Escape(example.Name)} Pattern").LeftJustified());
        console.MarkupLine($"Category: {CategoryLabel(example.Category)}");
        console.Write(new Text(example.Description + Environment.NewLine));
    }

    public bool Run(IPatternExample example)
    {
        console.Write(new Rule($"{Markup.Escape(example.Name)} Pattern").LeftJustified());
        try
        {
            console.MarkupLine($"[bold]Scenario: {Markup.Escape(example.Scenario)}[/]");
            example.Run(console.WriteLine);
        }
        catch (Exception exception)
        {
            console.MarkupLine($"[red]Example failed:[/] {Markup.Escape(exception.Message)}");
            return false;
        }

        console.MarkupLine("[green]Example completed successfully.[/]");
        return true;
    }

    public bool RunAll(IEnumerable<IPatternExample> examples)
    {
        var results = Enum.GetValues<PatternCategory>().Select(category => new CategoryResult(category)).ToList();
        foreach (var example in examples)
        {
            var category = example.Category;
            var result = results.Find(result => result.Category == category);
            if (result is null)
            {
                result = new CategoryResult(category);
                results.Add(result);
            }

            if (Run(example))
            {
                result.Passed++;
            }
            else
            {
                result.Failed++;
            }
        }

        var table = new Table().Title("Execution Summary").AddColumns("Category", "Total", "Passed", "Failed");
        var total = 0;
        var failures = 0;
        foreach (var result in results)
        {
            var count = result.Passed + result.Failed;
            table.AddRow(CategoryLabel(result.Category), count.ToString(), result.Passed.ToString(), result.Failed.ToString());
            total += count;
            failures += result.Failed;
        }

        console.Write(table);
        console.WriteLine($"Total: {total}");
        return failures == 0;
    }

    public void ShowDocumentation(IPatternExample example)
    {
        var patternFolder = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(example.Name).Replace(" ", string.Empty);
        var path = Path.Combine(AppContext.BaseDirectory, PatternDirectory, example.Category.ToString(), patternFolder, PatternGuide);
        ShowMarkdown(example.Name, path);
    }

    public void ShowComparison()
    {
        var path = Path.Combine(AppContext.BaseDirectory, ComparisonDirectory, ComparisonGuide);
        ShowMarkdown(ComparisonTitle, path);
    }

    private void ShowMarkdown(string title, string path)
    {
        try
        {
            var markdown = File.ReadAllText(path);
            console.Write(new Rule(Markup.Escape(title)).LeftJustified());
            console.Write(new Text(markdown));
            console.WriteLine();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            console.MarkupLine($"[red]Could not read the documentation for {Markup.Escape(title)}.[/]");
        }
    }

    private sealed class CategoryResult(PatternCategory category)
    {
        public PatternCategory Category { get; } = category;

        public int Passed { get; set; }

        public int Failed { get; set; }
    }
}
