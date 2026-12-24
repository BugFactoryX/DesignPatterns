namespace DesignPatterns.Tests.Presentation;

public sealed class ConsoleApplicationTests
{
    private const PatternCategory UndefinedCategory = (PatternCategory)99;
    private const string ExpectedOutputStart = "\n## Expected Output\n\n```text\n";
    private const string CodeFenceEnd = "\n```\n";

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
        var example = new AsyncExample(token => Task.Delay(System.Threading.Timeout.InfiniteTimeSpan, token));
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

    [Fact]
    public async Task RunPropagatesLinkedCallerCancellationAsync()
    {
        using var output = new StringWriter();
        using var caller = new CancellationTokenSource();
        var example = new AsyncExample(async token =>
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token);
            await caller.CancelAsync();
            linked.Token.ThrowIfCancellationRequested();
        });
        var app = CreateApplication(output, example);

        var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => app.RunAsync(["--run", example.Name], caller.Token));

        Assert.Equal(caller.Token, cancellation.CancellationToken);
        Assert.DoesNotContain("Example failed:", output.ToString());
    }

    [Fact]
    public async Task RunReportsIndependentCancellationWhileCallerIsActiveAsync()
    {
        using var output = new StringWriter();
        using var caller = new CancellationTokenSource();
        using var independent = new CancellationTokenSource();
        await independent.CancelAsync();
        var example = new AsyncExample(_ => Task.FromCanceled(independent.Token));
        var app = CreateApplication(output, example);

        var exitCode = await app.RunAsync(["--run", example.Name], caller.Token);

        Assert.Equal(1, exitCode);
        Assert.False(caller.IsCancellationRequested);
        Assert.Contains("Example failed:", output.ToString());
    }

    [Fact]
    public async Task RunGivesCallerPriorityWhenBothCancellationTokensAreSignaledAsync()
    {
        using var output = new StringWriter();
        using var caller = new CancellationTokenSource();
        using var independent = new CancellationTokenSource();
        await independent.CancelAsync();
        var example = new AsyncExample(async _ =>
        {
            await caller.CancelAsync();
            await Task.FromCanceled(independent.Token);
        });
        var app = CreateApplication(output, example);

        var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => app.RunAsync(["--run", example.Name], caller.Token));

        Assert.Equal(caller.Token, cancellation.CancellationToken);
        Assert.DoesNotContain("Example failed:", output.ToString());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RunReportsDeadlineOrFaultWhenCallerAlsoCancelsAsync(bool deadlineElapsed)
    {
        using var output = new StringWriter();
        using var caller = new CancellationTokenSource();
        Exception failure = deadlineElapsed
            ? new TimeoutException("The response deadline elapsed.")
            : new InvalidOperationException("The example could not complete.");
        var example = new AsyncExample(async _ =>
        {
            await caller.CancelAsync();
            throw failure;
        });
        var app = CreateApplication(output, example);

        var exitCode = await app.RunAsync(["--run", example.Name], caller.Token);

        Assert.Equal(1, exitCode);
        Assert.Contains($"Example failed: {failure.Message}", output.ToString());
    }

    [Fact]
    public async Task RunAllReportsEachRegisteredScenarioInOrderAndCountsEveryCategoryAsync()
    {
        using var output = new StringWriter();
        var registry = new PatternRegistry();
        var app = new ConsoleApplication(registry, CreateConsole(output));
        const string scenarioPrefix = "Scenario: ";

        var exitCode = await app.RunAsync(["--run-all"], CancellationToken.None);

        Assert.Equal(0, exitCode);
        var summary = output.ToString();
        var scenarios = summary.ReplaceLineEndings("\n").Split('\n')
            .Where(line => line.StartsWith(scenarioPrefix, StringComparison.Ordinal));
        Assert.Equal(registry.All.Select(example => scenarioPrefix + example.Scenario), scenarios);
        Assert.DoesNotContain("Example failed:", summary);
        Assert.DoesNotContain("Failed examples:", summary);
        Assert.Contains($"Total: {registry.All.Count}  Passed: {registry.All.Count}  Failed: 0", summary);
        foreach (var category in Enum.GetValues<PatternCategory>())
        {
            var label = category == PatternCategory.Application ? "Application & Data" : category.ToString();
            var count = registry.GetByCategory(category).Count;
            AssertSummaryRow(summary, label, count, count, 0);
        }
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
    [InlineData("..")]
    [InlineData("../..")]
    [InlineData(@"..\..")]
    [InlineData("../Creational")]
    [InlineData(@"..\Creational")]
    [InlineData("...")]
    [InlineData("-")]
    [InlineData("CON")]
    [InlineData("aux.txt")]
    [InlineData("COM1")]
    [InlineData("LPT2")]
    [InlineData("Bad|Name")]
    [InlineData("Bad:Name")]
    [InlineData("Bad?Name")]
    public async Task DocumentationRejectsNamesThatDoNotIdentifyOnePatternFolderAsync(string name)
    {
        using var output = new StringWriter();
        var example = new DemoExample(name, PatternCategory.Creational);
        var renderer = new PatternRenderer(CreateConsole(output));

        await renderer.ShowDocumentationAsync(example, CancellationToken.None);

        Assert.Contains($"Could not read the documentation for {name}.", output.ToString());
        Assert.DoesNotContain("Scroll up to read the guide.", output.ToString());
    }

    [Fact]
    public async Task InvalidGuideNameStillHonorsCallerCancellationAsync()
    {
        using var caller = new CancellationTokenSource();
        using var output = new StringWriter();
        var renderer = new PatternRenderer(CreateConsole(output));
        var example = new DemoExample("..", PatternCategory.Creational);
        await caller.CancelAsync();

        var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => renderer.ShowDocumentationAsync(example, caller.Token));

        Assert.Equal(caller.Token, cancellation.CancellationToken);
        Assert.Empty(output.ToString());
    }

    [Theory]
    [MemberData(nameof(RegisteredPatternNames))]
    public async Task RunWritesTheDocumentedExampleToTheSuppliedConsoleAsync(string name)
    {
        var registry = new PatternRegistry();
        var example = registry.Find(name);
        Assert.NotNull(example);

        using var documentation = new StringWriter();
        await new PatternRenderer(CreateConsole(documentation)).ShowDocumentationAsync(example, CancellationToken.None);
        var guide = documentation.ToString().Replace("\r\n", "\n", StringComparison.Ordinal);
        Assert.Contains($"\n# {name}\n", guide, StringComparison.Ordinal);
        var heading = guide.IndexOf(ExpectedOutputStart, StringComparison.Ordinal);
        Assert.True(heading >= 0, $"The rendered guide for {name} has no Expected Output section.");
        var outputStart = heading + ExpectedOutputStart.Length;
        var outputEnd = guide.IndexOf(CodeFenceEnd, outputStart, StringComparison.Ordinal);
        Assert.True(outputEnd > outputStart, $"The rendered guide for {name} has an empty or unclosed output block.");
        var expected = guide[outputStart..outputEnd];

        using var output = new StringWriter();
        var app = new ConsoleApplication(registry, CreateConsole(output));

        var exitCode = await app.RunAsync(["--run", name], CancellationToken.None);

        Assert.Equal(0, exitCode);
        var actual = output.ToString().Replace("\r\n", "\n", StringComparison.Ordinal);
        var headingEnd = actual.IndexOf('\n');
        Assert.True(headingEnd >= 0);
        Assert.Contains($"{name} Pattern", actual[..headingEnd], StringComparison.Ordinal);
        Assert.Equal($"{expected}\nExample completed successfully.\n", actual[(headingEnd + 1)..]);

        output.GetStringBuilder().Clear();
        var repeatedExitCode = await app.RunAsync(["--run", name], CancellationToken.None);

        Assert.Equal(0, repeatedExitCode);
        Assert.Equal(actual, output.ToString().Replace("\r\n", "\n", StringComparison.Ordinal));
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
            Enrichment = new ProfileEnrichment { UseDefaultEnrichers = false },
            Out = new AnsiConsoleOutput(output)
        });
        console.Profile.Width = 120;
        return console;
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
