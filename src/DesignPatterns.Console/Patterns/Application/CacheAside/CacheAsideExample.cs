namespace DesignPatterns.Console.Patterns.Application.CacheAside;

public sealed class CacheAsideExample : ISynchronousPatternExample
{
    public string Name => "Cache-Aside";

    public string Description => "Loads prices on a cache miss and invalidates stale entries after an update.";

    public string Scenario => "Reading and updating a product price";

    public PatternCategory Category => PatternCategory.Application;

    public void Run(Action<string> writeLine)
    {
        const string product = "BOOK";
        var store = new ProductPriceStore();
        store.SetPrice(product, 12.50m);
        var catalog = new PriceCatalog(store);

        writeLine(string.Create(CultureInfo.InvariantCulture,
            $"First read: {catalog.Find(product):0.00} EUR, store reads: {store.Reads}"));
        writeLine(string.Create(CultureInfo.InvariantCulture,
            $"Second read: {catalog.Find(product):0.00} EUR, store reads: {store.Reads}"));

        catalog.UpdatePrice(product, 14.00m);
        writeLine(string.Create(CultureInfo.InvariantCulture,
            $"Read after update: {catalog.Find(product):0.00} EUR, store reads: {store.Reads}"));
    }
}
