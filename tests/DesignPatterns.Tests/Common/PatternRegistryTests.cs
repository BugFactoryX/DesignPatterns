namespace DesignPatterns.Tests.Common;

public sealed class PatternRegistryTests
{
    [Fact]
    public void DefaultCatalogContainsAll38PatternsWithUniqueNamesAndCompleteMetadata()
    {
        var registry = new PatternRegistry();

        var patterns = registry.All;

        Assert.Equal(38, patterns.Count);
        Assert.Equal(patterns.Count, patterns.Select(pattern => pattern.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(patterns, pattern =>
        {
            Assert.False(string.IsNullOrWhiteSpace(pattern.Name));
            Assert.False(string.IsNullOrWhiteSpace(pattern.Description));
            Assert.False(string.IsNullOrWhiteSpace(pattern.Scenario));
            Assert.Contains($".Patterns.{pattern.Category}.", pattern.GetType().Namespace);
        });
    }

    [Fact]
    public void CatalogRegistersEveryConcreteRunnerInItsOwnPatternNamespace()
    {
        var registry = new PatternRegistry();
        var runners = typeof(IPatternExample).Assembly.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && typeof(IPatternExample).IsAssignableFrom(type))
            .OrderBy(type => type.FullName, StringComparer.Ordinal);

        var registered = registry.All.Select(example => example.GetType())
            .OrderBy(type => type.FullName, StringComparer.Ordinal);

        Assert.Equal(runners, registered);
        Assert.All(registry.All, example =>
        {
            var runner = example.GetType();
            Assert.EndsWith("Example", runner.Name, StringComparison.Ordinal);
            var folder = runner.Name[..^"Example".Length];
            var displayName = example.Name.Replace(" ", string.Empty).Replace("-", string.Empty);
            Assert.Equal(displayName, folder, ignoreCase: true);
            Assert.Equal($"DesignPatterns.Console.Patterns.{example.Category}.{folder}", runner.Namespace);
        });
    }

    [Theory]
    [InlineData(PatternCategory.Creational, 5)]
    [InlineData(PatternCategory.Structural, 7)]
    [InlineData(PatternCategory.Behavioral, 11)]
    [InlineData(PatternCategory.Application, 7)]
    [InlineData(PatternCategory.Resilience, 4)]
    [InlineData(PatternCategory.Integration, 4)]
    public void CategoryFilterReturnsOnlyItsRegisteredPatterns(PatternCategory category, int expectedCount)
    {
        var registry = new PatternRegistry();

        var patterns = registry.GetByCategory(category);

        Assert.Equal(expectedCount, patterns.Count);
        Assert.All(patterns, pattern => Assert.Equal(category, pattern.Category));
    }

    [Theory]
    [InlineData("aBsTrAcT fAcToRy", "Abstract Factory", PatternCategory.Creational)]
    [InlineData("aDaPtEr", "Adapter", PatternCategory.Structural)]
    [InlineData("sTrAtEgY", "Strategy", PatternCategory.Behavioral)]
    [InlineData("cAcHe-aSiDe", "Cache-Aside", PatternCategory.Application)]
    [InlineData("cIrCuIt bReAkEr", "Circuit Breaker", PatternCategory.Resilience)]
    [InlineData("pUbLiShEr-sUbScRiBeR", "Publisher-Subscriber", PatternCategory.Integration)]
    [InlineData("tRaNsAcTiOnAl iNbOx", "Transactional Inbox", PatternCategory.Integration)]
    public void FindMatchesDisplayNamesIgnoringCase(string input, string expectedName, PatternCategory expectedCategory)
    {
        var registry = new PatternRegistry();

        var example = registry.Find(input);

        Assert.NotNull(example);
        Assert.Equal(expectedName, example.Name);
        Assert.Equal(expectedCategory, example.Category);
    }

    [Fact]
    public void FindReturnsNullForAnUnknownPattern()
    {
        var registry = new PatternRegistry();

        var example = registry.Find("Unknown");

        Assert.Null(example);
    }

    [Fact]
    public void DuplicateRegistrationIsRejected()
    {
        IPatternExample[] examples = [new SingletonExample(), new SingletonExample()];

        Assert.Throws<ArgumentException>(() => new PatternRegistry(examples));
    }

    [Fact]
    public void RegistrationRejectsANullCatalogEntry()
    {
        IPatternExample[] examples = [new SingletonExample(), null!];

        var exception = Assert.Throws<ArgumentException>(() => new PatternRegistry(examples));

        Assert.Equal("examples", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("\t\u00a0 ")]
    [InlineData(" Pattern")]
    [InlineData("Pattern\t")]
    [InlineData("\u00a0Pattern\u2003")]
    public void RegistrationRejectsEmptyOrUntrimmedNames(string name)
    {
        IPatternExample[] examples = [new NamedExample(name)];

        var exception = Assert.Throws<ArgumentException>(() => new PatternRegistry(examples));

        Assert.Equal("examples", exception.ParamName);
    }

    private sealed class NamedExample(string name) : ISynchronousPatternExample
    {
        public string Name { get; } = name;

        public string Description => "Verifies a supplied pattern name.";

        public string Scenario => "Registering an example by name";

        public PatternCategory Category => PatternCategory.Creational;

        public void Run(Action<string> writeLine) => writeLine(Name);
    }
}
