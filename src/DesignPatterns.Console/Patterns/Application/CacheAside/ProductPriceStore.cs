namespace DesignPatterns.Console.Patterns.Application.CacheAside;

public sealed class ProductPriceStore
{
    private readonly Dictionary<string, decimal> _prices = new(StringComparer.Ordinal);

    public int Reads { get; private set; }

    public decimal? Find(string productCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productCode);
        Reads++;
        return _prices.TryGetValue(productCode, out var price) ? price : null;
    }

    public void SetPrice(string productCode, decimal price)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productCode);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        _prices[productCode] = price;
    }
}
