namespace DesignPatterns.Console.Patterns.Creational.Singleton;

public sealed class SingletonExample : ISynchronousPatternExample
{
    public string Name => "Singleton";

    public string Description => "Provides one lazily initialized, thread-safe application configuration.";

    public PatternCategory Category => PatternCategory.Creational;

    public string Scenario => "Shared application configuration";

    public void Run(Action<string> writeLine)
    {
        var displaySettings = ApplicationConfiguration.Instance;
        var pagingSettings = ApplicationConfiguration.Instance;

        writeLine($"Theme: {displaySettings.Theme}");
        writeLine($"Page size: {pagingSettings.PageSize}");
        writeLine($"Same instance: {ReferenceEquals(displaySettings, pagingSettings)}");
    }
}
