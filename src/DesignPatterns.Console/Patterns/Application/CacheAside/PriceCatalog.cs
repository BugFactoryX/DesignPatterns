namespace DesignPatterns.Console.Patterns.Application.CacheAside;

public sealed class PriceCatalog(ProductPriceStore store)
{
    private readonly Dictionary<string, decimal> _cache = new(StringComparer.Ordinal);

    public decimal? Find(string productCode)
    {
        if (_cache.TryGetValue(productCode, out var cachedPrice))
        {
            return cachedPrice;
        }

        var price = store.Find(productCode);
        if (price is { } knownPrice)
        {
            _cache.Add(productCode, knownPrice);
        }

        return price;
    }

    public void UpdatePrice(string productCode, decimal price)
    {
        store.SetPrice(productCode, price);
        _cache.Remove(productCode);
    }
}
