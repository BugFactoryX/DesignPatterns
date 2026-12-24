namespace DesignPatterns.Console.Presentation;

public sealed class PatternRenderer(IAnsiConsole console)
{
    internal const string ComparisonTitle = "Compare Patterns";

    private const string PatternDirectory = "Patterns";
    private const string ComparisonDirectory = "Docs";
    private const string PatternGuide = "README.md";
    private const string ComparisonGuide = "PATTERN_COMPARISON.md";
    private const string ReservedDeviceNumbers = "123456789¹²³";
    private const int MenuPrefixWidth = 2;
    private const string MenuSeparator = " - ";

    public static string CategoryLabel(PatternCategory category)
    {
        var color = category switch
        {
            PatternCategory.Creational => "green",
            PatternCategory.Structural => "cyan",
            PatternCategory.Behavioral => "magenta",
            PatternCategory.Application => "yellow",
            PatternCategory.Resilience => "red",
            PatternCategory.Integration => "blue",
            _ => "white"
        };

        var name = category == PatternCategory.Application ? "Application & Data" : category.ToString();
        return $"[{color}]{name}[/]";
    }

    public void List(IEnumerable<IPatternExample> examples)
    {
        var table = new Table().Border(TableBorder.Simple).Title("Design Patterns").AddColumns("Pattern", "Category", "Description");
        foreach (var example in examples)
        {
            table.AddRow(new Text(example.Name), new Markup(CategoryLabel(example.Category)), new Text(example.Description));
        }

        console.Write(table);
    }

    public async Task ShowDetailsAsync(IPatternExample example, CancellationToken cancellationToken)
    {
        WriteHeading($"{example.Name} Pattern");
        console.MarkupLine($"Category: {CategoryLabel(example.Category)}");
        if (await ReadMarkdownAsync(PatternGuidePath(example), cancellationToken) is { } guide &&
            ReadDifficulty(guide) is { } difficulty)
        {
            console.WriteLine($"Difficulty: {difficulty}");
        }

        console.MarkupLine($"[bold]What it shows[/] {Markup.Escape(example.Description)}");
        console.MarkupLine($"[bold]Try it with[/] {Markup.Escape(example.Scenario)}");
        console.WriteLine();
    }

    public async Task<bool> RunAsync(IPatternExample example, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        WriteHeading($"{example.Name} Pattern");
        try
        {
            console.MarkupLine($"[bold]Scenario: {Markup.Escape(example.Scenario)}[/]");
            await example.RunAsync(console.WriteLine, cancellationToken);
        }
        catch (OperationCanceledException cancellation)
            when (cancellationToken.IsCancellationRequested && cancellation.CancellationToken.IsCancellationRequested)
        {
            if (cancellation.CancellationToken == cancellationToken)
            {
                throw;
            }

            throw new OperationCanceledException(cancellation.Message, cancellation, cancellationToken);
        }
        catch (Exception exception)
        {
            console.MarkupLine($"[red]Example failed:[/] {Markup.Escape(exception.Message)}");
            return false;
        }

        console.MarkupLine("[green]Example completed successfully.[/]");
        return true;
    }

    public async Task<bool> RunAllAsync(IEnumerable<IPatternExample> examples, CancellationToken cancellationToken)
    {
        var results = Enum.GetValues<PatternCategory>().Select(category => new CategoryResult(category)).ToList();
        var failedExamples = new List<string>();
        foreach (var example in examples)
        {
            var category = example.Category;
            var result = results.Find(result => result.Category == category);
            if (result is null)
            {
                result = new CategoryResult(category);
                results.Add(result);
            }

            if (await RunAsync(example, cancellationToken))
            {
                result.Passed++;
            }
            else
            {
                result.Failed++;
                failedExamples.Add(example.Name);
            }
        }

        var table = new Table().Border(TableBorder.Simple).Title("Execution Summary").AddColumns("Category", "Total", "Passed", "Failed");
        var total = 0;
        foreach (var result in results)
        {
            var count = result.Passed + result.Failed;
            table.AddRow(CategoryLabel(result.Category), count.ToString(), result.Passed.ToString(), result.Failed.ToString());
            total += count;
        }

        console.Write(table);
        console.WriteLine($"Total: {total}  Passed: {total - failedExamples.Count}  Failed: {failedExamples.Count}");
        if (failedExamples.Count > 0)
        {
            console.MarkupLine($"[red]Failed examples:[/] {Markup.Escape(string.Join(", ", failedExamples))}");
        }
        else if (total > 0)
        {
            console.MarkupLine("[green]All runs completed successfully.[/]");
        }

        return failedExamples.Count == 0;
    }

    public Task ShowDocumentationAsync(IPatternExample example, CancellationToken cancellationToken)
    {
        return ShowMarkdownAsync(example.Name, PatternGuidePath(example), cancellationToken);
    }

    public Task ShowComparisonAsync(CancellationToken cancellationToken)
    {
        var path = Path.Combine(AppContext.BaseDirectory, ComparisonDirectory, ComparisonGuide);
        return ShowMarkdownAsync(ComparisonTitle, path, cancellationToken);
    }

    internal static string CategoryDescription(PatternCategory category)
    {
        return category switch
        {
            PatternCategory.Creational => "Choose how objects are made.",
            PatternCategory.Structural => "Fit existing objects together.",
            PatternCategory.Behavioral => "Decide how objects work together.",
            PatternCategory.Application => "Organize application logic and data.",
            PatternCategory.Resilience => "Handle failures and recover.",
            PatternCategory.Integration => "Connect independent parts through messages.",
            _ => string.Empty
        };
    }

    internal void WriteHeading(string title)
    {
        console.Write(new Rule($"[bold cyan]{Markup.Escape(title)}[/]").LeftJustified());
    }

    internal string MenuLabel(string label, string description, int indentation = 0)
    {
        var width = Markup.Remove(label).Length + MenuSeparator.Length + description.Length + MenuPrefixWidth + indentation;
        return width < console.Profile.Width ? $"{label}[grey]{MenuSeparator}{Markup.Escape(description)}[/]" : label;
    }

    private static string? PatternGuidePath(IPatternExample example)
    {
        var folder = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(example.Name)
            .Replace(" ", string.Empty).Replace("-", string.Empty);
        if (!IsPortableFolder(folder))
        {
            return null;
        }

        return Path.Combine(AppContext.BaseDirectory, PatternDirectory, example.Category.ToString(), folder, PatternGuide);
    }

    private static bool IsPortableFolder(string folder)
    {
        if (folder.Length == 0 || folder.EndsWith('.') || folder.Any(char.IsControl) ||
            folder.IndexOfAny(['/', '\\', ':', '<', '>', '"', '|', '?', '*']) >= 0)
        {
            return false;
        }

        var stem = folder.Split('.', 2)[0].ToUpperInvariant();
        if (stem is "CON" or "PRN" or "AUX" or "NUL")
        {
            return false;
        }

        return !(stem.Length == 4 && ReservedDeviceNumbers.Contains(stem[3]) &&
            (stem.StartsWith("COM", StringComparison.Ordinal) || stem.StartsWith("LPT", StringComparison.Ordinal)));
    }

    private static string? ReadDifficulty(string guide)
    {
        var lines = guide.ReplaceLineEndings("\n").Split('\n');
        var heading = Array.IndexOf(lines, "## Difficulty");
        if (heading < 0)
        {
            return null;
        }

        var line = lines.Skip(heading + 1).FirstOrDefault(candidate => !string.IsNullOrWhiteSpace(candidate));
        return line?.Split("**", 3) is [_, { Length: > 0 } difficulty, _] ? difficulty : null;
    }

    private async Task ShowMarkdownAsync(string title, string? path, CancellationToken cancellationToken)
    {
        var markdown = await ReadMarkdownAsync(path, cancellationToken);
        if (markdown is null)
        {
            console.MarkupLine($"[red]Could not read the documentation for {Markup.Escape(title)}.[/]");
            return;
        }

        WriteHeading(title);
        console.WriteLine("Scroll up to read the guide. On GitHub you can follow links and see the diagrams.");
        console.WriteLine();

        var headingStyle = new Style(decoration: Decoration.Bold);
        var inCodeBlock = false;
        using var reader = new StringReader(markdown);
        while (reader.ReadLine() is { } line)
        {
            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                inCodeBlock = !inCodeBlock;
            }

            var isHeading = !inCodeBlock && (line.StartsWith("# ", StringComparison.Ordinal) || line.StartsWith("## ", StringComparison.Ordinal));
            var content = line + Environment.NewLine;
            console.Write(isHeading ? new Text(content, headingStyle) : new Text(content));
        }

        console.WriteLine();
    }

    private static async Task<string?> ReadMarkdownAsync(string? path, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (path is null)
        {
            return null;
        }

        try
        {
            return await File.ReadAllTextAsync(path, cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private sealed class CategoryResult(PatternCategory category)
    {
        public PatternCategory Category { get; } = category;

        public int Passed { get; set; }

        public int Failed { get; set; }
    }
}
