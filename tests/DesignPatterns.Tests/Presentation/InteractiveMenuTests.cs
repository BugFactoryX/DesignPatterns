namespace DesignPatterns.Tests.Presentation;

public sealed class InteractiveMenuTests
{
    private const int BehavioralCategory = 2;
    private const int AllPatterns = 6;
    private const int SingleCategoryAllPatterns = 1;
    private const int CompareOffset = 1;
    private const int RunAllOffset = 2;
    private const int AboutOffset = 3;
    private const int ExitOffset = 4;
    private const int Exit = AllPatterns + ExitOffset;

    private const int FirstPattern = 0;
    private const int RunExample = 0;
    private const int ViewDocumentation = 1;
    private const int BackToList = 2;
    private const int BackToMainFromPattern = 3;

    [Theory]
    [InlineData(PatternCategory.Behavioral, "Behavioral", "Strategy", "Beginner")]
    [InlineData(PatternCategory.Behavioral, "Behavioral", "Chain of Responsibility", "Intermediate")]
    [InlineData(PatternCategory.Application, "Application & Data", "Cache-Aside", "Intermediate")]
    [InlineData(PatternCategory.Application, "Application & Data", "CQRS", "Intermediate")]
    [InlineData(PatternCategory.Resilience, "Resilience", "Circuit Breaker", "Intermediate")]
    [InlineData(PatternCategory.Resilience, "Resilience", "Timeout", "Intermediate")]
    [InlineData(PatternCategory.Resilience, "Resilience", "Bulkhead", "Intermediate")]
    [InlineData(PatternCategory.Integration, "Integration", "Publisher-Subscriber", "Intermediate")]
    [InlineData(PatternCategory.Integration, "Integration", "Transactional Outbox", "Advanced")]
    [InlineData(PatternCategory.Integration, "Integration", "Transactional Inbox", "Advanced")]
    [InlineData(PatternCategory.Integration, "Integration", "Saga", "Advanced")]
    public async Task CategoryMenuDisplaysTheLiteralGuideAndReturnsThroughBothMenuLevelsAsync(PatternCategory category, string label,
        string patternName, string difficulty)
    {
        using var output = new StringWriter();
        var registry = new PatternRegistry();
        var patterns = registry.GetByCategory(category);
        var patternIndex = Enumerable.Range(0, patterns.Count).First(index => patterns[index].Name == patternName);
        var backToMainFromList = patterns.Count;
        var console = CreateConsole(output,
            (int)category, patternIndex, ViewDocumentation, BackToList, backToMainFromList, Exit);

        var exitCode = await new ConsoleApplication(registry, console).RunAsync([], CancellationToken.None);

        var screen = output.ToString();
        Assert.Equal(0, exitCode);
        Assert.Contains("Classic Design Patterns", screen);
        Assert.Contains("Modern Design Patterns", screen);
        Assert.Contains($"{label} Patterns ({patterns.Count})", screen);
        Assert.Contains($"Difficulty: {difficulty}", screen);
        Assert.Contains("Scroll up to read the guide.", screen);
        Assert.Contains($"# {patternName}", screen);
        Assert.Contains("## Without the Pattern", screen);
        Assert.Contains($"[{label}](../README.md)", screen);
        Assert.Contains("Back to Category", screen);
        Assert.Contains("Back to Main Menu", screen);
    }

    [Theory]
    [InlineData(30, false)]
    [InlineData(120, true)]
    public async Task CategoryMenuShowsScenarioHintsWhenTheyFitAsync(int width, bool showsScenario)
    {
        using var output = new StringWriter();
        var registry = new PatternRegistry();
        var backToMainFromList = registry.GetByCategory(PatternCategory.Behavioral).Count;
        var console = CreateConsole(output, BehavioralCategory, backToMainFromList, Exit);
        console.Profile.Width = width;

        var exitCode = await new ConsoleApplication(registry, console).RunAsync([], CancellationToken.None);

        Assert.Equal(0, exitCode);
        var screen = output.ToString();
        Assert.Contains("Choose a pattern or go back.", screen);
        Assert.Contains("Chain of Responsibility", screen);
        Assert.Equal(showsScenario, screen.Contains("Payment processing", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AllPatternsMenuCanRepeatAnExampleAndOpenComparisonAndAboutAsync()
    {
        using var output = new StringWriter();
        var example = new CountingExample();
        var registry = new PatternRegistry([example]);
        var console = CreateConsole(output,
            SingleCategoryAllPatterns, FirstPattern, RunExample, RunExample, BackToList, FirstPattern,
            BackToMainFromPattern, SingleCategoryAllPatterns + CompareOffset, SingleCategoryAllPatterns + RunAllOffset,
            SingleCategoryAllPatterns + AboutOffset, SingleCategoryAllPatterns + ExitOffset);

        var exitCode = await new ConsoleApplication(registry, console).RunAsync([], CancellationToken.None);

        var screen = output.ToString();
        Assert.Equal(0, exitCode);
        Assert.Equal(3, example.ExecutionCount);
        Assert.Contains("All Design Patterns (1)", screen);
        Assert.DoesNotContain("Modern Design Patterns", screen);
        Assert.Contains("## Factory Method vs. Abstract Factory", screen);
        Assert.Contains("Execution Summary", screen);
        Assert.Contains("https://github.com/BugFactoryX/DesignPatterns", screen);
    }

    [Fact]
    public async Task InteractiveMenusDisplayFailuresAndStillAllowExitAsync()
    {
        using var output = new StringWriter();
        var example = new CountingExample(fail: true);
        var registry = new PatternRegistry([example]);
        var console = CreateConsole(output,
            SingleCategoryAllPatterns, FirstPattern, RunExample, BackToMainFromPattern,
            SingleCategoryAllPatterns + RunAllOffset, SingleCategoryAllPatterns + ExitOffset);

        var exitCode = await new ConsoleApplication(registry, console).RunAsync([], CancellationToken.None);

        var screen = output.ToString();
        Assert.Equal(0, exitCode);
        Assert.Equal(2, example.ExecutionCount);
        Assert.Contains("last run failed", screen);
        Assert.Contains("One or more examples failed.", screen);
    }

    [Fact]
    public async Task LinkedCallerCancellationLeavesTheMenuWithoutAnExampleFailureAsync()
    {
        using var output = new StringWriter();
        using var caller = new CancellationTokenSource();
        var example = new AsyncExample(async token =>
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token);
            await caller.CancelAsync();
            linked.Token.ThrowIfCancellationRequested();
        });
        var console = CreateConsole(output, SingleCategoryAllPatterns, FirstPattern, RunExample);
        var app = new ConsoleApplication(new PatternRegistry([example]), console);

        var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => app.RunAsync([], caller.Token));

        Assert.Equal(caller.Token, cancellation.CancellationToken);
        Assert.Equal(caller.Token, example.ObservedToken);
        Assert.DoesNotContain("Example failed:", output.ToString());
    }

    [Fact]
    public async Task InteractiveRunWritesTheRealExampleToTheSuppliedConsoleAsync()
    {
        using var output = new StringWriter();
        var console = CreateConsole(output,
            AllPatterns, FirstPattern, RunExample, BackToMainFromPattern, Exit);
        var application = new ConsoleApplication(new PatternRegistry(), console);

        var exitCode = await application.RunAsync([], CancellationToken.None);

        Assert.Equal(0, exitCode);
        var screen = output.ToString();
        Assert.Contains("Windows button | Windows checkbox", screen);
        Assert.Contains("macOS button | macOS checkbox", screen);
    }

    [Fact]
    public async Task TerminalWithoutAnsiSupportGetsCliUsageInsteadOfAPromptAsync()
    {
        using var output = new StringWriter();
        var console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Ansi = AnsiSupport.No,
            Interactive = InteractionSupport.Yes,
            Enrichment = new ProfileEnrichment { UseDefaultEnrichers = false },
            Out = new AnsiConsoleOutput(output)
        });
        var application = new ConsoleApplication(new PatternRegistry(), console);

        var exitCode = await application.RunAsync([], CancellationToken.None);

        Assert.Equal(2, exitCode);
        Assert.Contains("with ANSI support", output.ToString());
    }

    private static IAnsiConsole CreateConsole(StringWriter output, params int[] choices)
    {
        var console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Ansi = AnsiSupport.Yes,
            Interactive = InteractionSupport.Yes,
            Enrichment = new ProfileEnrichment { UseDefaultEnrichers = false },
            Out = new AnsiConsoleOutput(output)
        });
        console.Profile.Width = 120;
        console.Profile.Height = 40;

        var keys = choices.SelectMany(index => Enumerable.Repeat(ConsoleKey.DownArrow, index).Append(ConsoleKey.Enter));
        return new ConsoleWithKeys(console, new KeyInput(keys));
    }

    private sealed class ConsoleWithKeys(IAnsiConsole console, IAnsiConsoleInput input) : IAnsiConsole
    {
        public Profile Profile => console.Profile;

        public IAnsiConsoleCursor Cursor => console.Cursor;

        public IAnsiConsoleInput Input => input;

        public IExclusivityMode ExclusivityMode => console.ExclusivityMode;

        public RenderPipeline Pipeline => console.Pipeline;

        public void Clear(bool home) => console.Clear(home);

        public void Write(IRenderable renderable) => console.Write(renderable);

        public void WriteAnsi(Action<AnsiWriter> write) => console.WriteAnsi(write);
    }

    private sealed class KeyInput(IEnumerable<ConsoleKey> keys) : IAnsiConsoleInput
    {
        private readonly Queue<ConsoleKey> _keys = new(keys);

        public bool IsKeyAvailable() => _keys.Count > 0;

        public ConsoleKeyInfo? ReadKey(bool intercept)
        {
            if (!_keys.TryDequeue(out var key))
            {
                throw new InvalidOperationException("The menu requested more keys than the test supplied.");
            }

            return new ConsoleKeyInfo('\0', key, false, false, false);
        }

        public Task<ConsoleKeyInfo?> ReadKeyAsync(bool intercept, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(ReadKey(intercept));
        }
    }

    private sealed class CountingExample(bool fail = false) : ISynchronousPatternExample
    {
        public string Name => "Counting Example";

        public string Description => "Counts each invocation.";

        public string Scenario => "Controlled example execution";

        public PatternCategory Category => PatternCategory.Creational;

        public int ExecutionCount { get; private set; }

        public void Run(Action<string> writeLine)
        {
            ExecutionCount++;
            if (fail)
            {
                throw new InvalidOperationException("The scripted example failed.");
            }
        }
    }
}
