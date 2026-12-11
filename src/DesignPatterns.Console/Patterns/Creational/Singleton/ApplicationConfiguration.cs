namespace DesignPatterns.Console.Patterns.Creational.Singleton;

public sealed class ApplicationConfiguration
{
    private static readonly Lazy<ApplicationConfiguration> _instance =
        new(() => new ApplicationConfiguration(), LazyThreadSafetyMode.ExecutionAndPublication);

    private ApplicationConfiguration()
    {
    }

    public static ApplicationConfiguration Instance => _instance.Value;

    public string Theme => "Dark";

    public int PageSize => 20;
}
