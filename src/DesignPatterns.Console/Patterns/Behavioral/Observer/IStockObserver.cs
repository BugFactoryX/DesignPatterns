namespace DesignPatterns.Console.Patterns.Behavioral.Observer;

public interface IStockObserver
{
    void PriceChanged(StockPriceChange change);
}
