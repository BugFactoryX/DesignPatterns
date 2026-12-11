namespace DesignPatterns.Tests.Common;

public sealed class ConsoleApplicationTests
{
    private const PatternCategory UndefinedCategory = (PatternCategory)99;
    private const string ExpectedOutputStart = "## Expected Output\n\n```text\n";
    private const string CodeFenceEnd = "\n```";
    private const string ExampleSuffix = "Example";

    public static TheoryData<string> RegisteredPatternNames
    {
        get
        {
            var cases = new TheoryData<string>();
            foreach (var example in new PatternRegistry().All)
            {
                cases.Add(example.Name);
            }

            return cases;
        }
    }

    [Theory]
    [InlineData("--help", "--run-all")]
    [InlineData("--list", "Demo Example")]
    public async Task InformationalCommandsReturnSuccessAsync(string option, string expectedText)
    {
        using var output = new StringWriter();
        var example = new DemoExample("Demo Example", PatternCategory.Creational);
        var app = CreateApplication(output, example);

        var exitCode = await app.RunAsync([option], CancellationToken.None);

        Assert.Equal(0, exitCode);
        Assert.Contains(expectedText, output.ToString());
        Assert.Equal(0, example.Runs);
    }

    [Theory]
    [InlineData("--missing", "Invalid arguments")]
    [InlineData("--run", "Provide a pattern name")]
    public async Task InvalidCommandsReturnAnArgumentErrorAsync(string option, string expectedText)
    {
        using var output = new StringWriter();
        var app = CreateApplication(output);

        var exitCode = await app.RunAsync([option], CancellationToken.None);

        Assert.Equal(2, exitCode);
        Assert.Contains(expectedText, output.ToString());
    }

    [Fact]
    public async Task RunFindsAMultiWordNameWithoutMatchingCaseAsync()
    {
        using var output = new StringWriter();
        var example = new DemoExample("Demo Example", PatternCategory.Creational);
        var app = CreateApplication(output, example);

        var exitCode = await app.RunAsync(["--run", "dEMO eXAMPLE"], CancellationToken.None);

        Assert.Equal(0, exitCode);
        Assert.Equal(1, example.Runs);
    }

    [Fact]
    public async Task UnknownPatternReturnsAnArgumentErrorAndDisplaysLiteralInputAsync()
    {
        using var output = new StringWriter();
        var app = CreateApplication(output);

        var exitCode = await app.RunAsync(["--run", "[unknown]"], CancellationToken.None);

        Assert.Equal(2, exitCode);
        Assert.Contains("Unknown pattern '[unknown]'", output.ToString());
    }

    [Fact]
    public async Task ExtraArgumentsAreRejectedAsync()
    {
        using var output = new StringWriter();
        var app = CreateApplication(output);

        var exitCode = await app.RunAsync(["--list", "extra"], CancellationToken.None);

        Assert.Equal(2, exitCode);
        Assert.Contains("Invalid arguments", output.ToString());
    }

    [Fact]
    public async Task NoArgumentsInARedirectedConsoleExplainHowToUseTheCliAsync()
    {
        using var output = new StringWriter();
        var app = CreateApplication(output);

        var exitCode = await app.RunAsync([], CancellationToken.None);

        Assert.Equal(2, exitCode);
        Assert.Contains("interactive terminal", output.ToString());
    }

    [Fact]
    public async Task RunReportsAnExampleFailureAsync()
    {
        using var output = new StringWriter();
        var example = new DemoExample("Broken", PatternCategory.Behavioral, fail: true);
        var app = CreateApplication(output, example);

        var exitCode = await app.RunAsync(["--run", "Broken"], CancellationToken.None);

        Assert.Equal(1, exitCode);
        Assert.Contains("Example failed: [demo failure]", output.ToString());
    }

    [Fact]
    public async Task RunAllPropagatesCallerCancellationWithoutRunningTheNextExampleAsync()
    {
        using var output = new StringWriter();
        using var caller = new CancellationTokenSource();
        var example = new CancellableExample();
        var next = new DemoExample("Next", PatternCategory.Resilience);
        var app = CreateApplication(output, example, next);
        var run = app.RunAsync(["--run-all"], caller.Token);

        await caller.CancelAsync();

        var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run);
        Assert.Equal(caller.Token, cancellation.CancellationToken);
        Assert.Equal(caller.Token, example.ObservedToken);
        Assert.Equal(0, next.Runs);
        Assert.DoesNotContain("Example failed:", output.ToString());
    }

    [Theory]
    [InlineData(PatternCategory.Structural, "Structural")]
    [InlineData(PatternCategory.Resilience, "Resilience")]
    public async Task RunAllContinuesAfterAFailureAndSummarizesActualResultsAsync(PatternCategory category, string label)
    {
        using var output = new StringWriter();
        var broken = new DemoExample("Broken", category, fail: true);
        var working = new DemoExample("Working", category);
        var app = CreateApplication(output, broken, working);

        var exitCode = await app.RunAsync(["--run-all"], CancellationToken.None);

        Assert.Equal(1, exitCode);
        Assert.Equal(1, broken.Runs);
        Assert.Equal(1, working.Runs);
        AssertSummaryRow(output.ToString(), label, 2, 1, 1);
        Assert.Contains("Total: 2  Passed: 1  Failed: 1", output.ToString());
        Assert.Contains("Failed examples: Broken", output.ToString());
        Assert.Contains("Example failed: [demo failure]", output.ToString());
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 1)]
    public async Task RunAllCountsEachOutcomeAndReturnsTheExpectedExitCodeAsync(int failureCount, int expectedExitCode)
    {
        using var output = new StringWriter();
        var first = new DemoExample("First", PatternCategory.Creational, fail: failureCount >= 1);
        var second = new DemoExample("Second", PatternCategory.Creational, fail: failureCount >= 2);
        var last = new DemoExample("Last", PatternCategory.Behavioral, fail: failureCount >= 3);
        var app = CreateApplication(output, first, second, last);

        var exitCode = await app.RunAsync(["--run-all"], CancellationToken.None);

        Assert.Equal(expectedExitCode, exitCode);
        Assert.Equal(1, first.Runs);
        Assert.Equal(1, second.Runs);
        Assert.Equal(1, last.Runs);
        var summary = output.ToString();
        var creationalFailures = Math.Min(2, failureCount);
        var behavioralFailures = failureCount - creationalFailures;
        AssertSummaryRow(summary, "Creational", 2, 2 - creationalFailures, creationalFailures);
        AssertSummaryRow(summary, "Structural", 0, 0, 0);
        AssertSummaryRow(summary, "Behavioral", 1, 1 - behavioralFailures, behavioralFailures);
        Assert.Contains($"Total: 3  Passed: {3 - failureCount}  Failed: {failureCount}", summary);
    }

    [Fact]
    public async Task RunAllRetainsFailedResultsOutsideTheKnownCategoryRowsAsync()
    {
        using var output = new StringWriter();
        var broken = new DemoExample("Uncategorized", UndefinedCategory, fail: true);
        var working = new DemoExample("Working", PatternCategory.Behavioral);
        var renderer = new PatternRenderer(CreateConsole(output));

        var success = await renderer.RunAllAsync([broken, working], CancellationToken.None);

        Assert.False(success);
        Assert.Equal(1, broken.Runs);
        Assert.Equal(1, working.Runs);
        var summary = output.ToString();
        Assert.Contains("Example failed: [demo failure]", summary);
        AssertSummaryRow(summary, UndefinedCategory.ToString(), 1, 0, 1);
        AssertSummaryRow(summary, "Behavioral", 1, 1, 0);
        Assert.Contains("Total: 2", summary);
    }

    [Fact]
    public void ApplicationCatalogRejectsAnUndefinedCategoryBeforeRunning()
    {
        using var output = new StringWriter();
        var invalid = new DemoExample("Uncategorized", UndefinedCategory);

        var exception = Assert.Throws<ArgumentException>(() => CreateApplication(output, invalid));

        Assert.Equal("examples", exception.ParamName);
        Assert.Equal(0, invalid.Runs);
    }

    [Theory]
    [MemberData(nameof(RegisteredPatternNames))]
    public async Task RunWritesTheDocumentedExampleToTheSuppliedConsoleAsync(string name)
    {
        using var output = new StringWriter();
        var registry = new PatternRegistry();
        var example = registry.Find(name);
        Assert.NotNull(example);
        var folder = example.GetType().Name[..^ExampleSuffix.Length];
        var guidePath = Path.Combine(AppContext.BaseDirectory, "Patterns", example.Category.ToString(), folder, "README.md");
        var guide = (await File.ReadAllTextAsync(guidePath)).ReplaceLineEndings("\n");
        var heading = guide.IndexOf(ExpectedOutputStart, StringComparison.Ordinal);
        Assert.True(heading >= 0);
        var outputStart = heading + ExpectedOutputStart.Length;
        var outputEnd = guide.IndexOf(CodeFenceEnd, outputStart, StringComparison.Ordinal);
        Assert.True(outputEnd > outputStart);
        var expected = guide[outputStart..outputEnd];
        var app = new ConsoleApplication(registry, CreateConsole(output));

        var exitCode = await app.RunAsync(["--run", name], CancellationToken.None);

        Assert.Equal(0, exitCode);
        Assert.Contains(expected, output.ToString().ReplaceLineEndings("\n"));
    }

    private static void AssertSummaryRow(string summary, string category, int total, int passed, int failed)
    {
        Assert.Matches($@"{category}[^\d\r\n]+{total}[^\d\r\n]+{passed}[^\d\r\n]+{failed}", summary);
    }

    private static ConsoleApplication CreateApplication(StringWriter output, params IPatternExample[] examples)
    {
        return new ConsoleApplication(new PatternRegistry(examples), CreateConsole(output));
    }

    private static IAnsiConsole CreateConsole(StringWriter output)
    {
        var console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Ansi = AnsiSupport.No,
            Interactive = InteractionSupport.No,
            Out = new AnsiConsoleOutput(output)
        });
        console.Profile.Width = 120;
        return console;
    }

    private sealed class CancellableExample : IPatternExample
    {
        public string Name => "Cancellable";

        public string Description => "Verifies caller cancellation.";

        public string Scenario => "Controlled cancellation";

        public PatternCategory Category => PatternCategory.Resilience;

        public CancellationToken ObservedToken { get; private set; }

        public Task RunAsync(Action<string> writeLine, CancellationToken cancellationToken)
        {
            ObservedToken = cancellationToken;
            return Task.Delay(System.Threading.Timeout.InfiniteTimeSpan, cancellationToken);
        }
    }

    private sealed class DemoExample(string name, PatternCategory category, bool fail = false) : ISynchronousPatternExample
    {
        public string Name { get; } = name;

        public string Description => "A test example.";

        public string Scenario => "Controlled example execution";

        public PatternCategory Category { get; } = category;

        public int Runs { get; private set; }

        public void Run(Action<string> writeLine)
        {
            Runs++;
            if (fail)
            {
                throw new InvalidOperationException("[demo failure]");
            }
        }
    }
}
