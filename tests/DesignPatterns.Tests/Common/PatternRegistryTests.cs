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
}
