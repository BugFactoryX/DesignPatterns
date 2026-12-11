namespace DesignPatterns.Console.Patterns.Behavioral.Observer;

public sealed class PriceDisplay : IStockObserver
{
    private readonly List<StockPriceChange> _updates = [];

    public PriceDisplay()
    {
        Updates = _updates.AsReadOnly();
    }

    public IReadOnlyList<StockPriceChange> Updates { get; }

    public void PriceChanged(StockPriceChange change) => _updates.Add(change);
}
