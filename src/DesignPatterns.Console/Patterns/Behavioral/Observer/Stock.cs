namespace DesignPatterns.Console.Patterns.Behavioral.Observer;

public sealed class Stock
{
    private readonly List<IStockObserver> _observers = [];
    private readonly Queue<Notification> _pendingNotifications = new();
    private bool _isDispatching;

    public Stock(string symbol, decimal initialPrice)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(symbol);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialPrice);
        Symbol = symbol;
        Price = initialPrice;
    }

    public string Symbol { get; }

    public decimal Price { get; private set; }

    public void Subscribe(IStockObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IStockObserver observer) => _observers.Remove(observer);

    public void SetPrice(decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);
        if (Price == price)
        {
            return;
        }

        var change = new StockPriceChange(Symbol, Price, price);
        Price = price;

        _pendingNotifications.Enqueue(new Notification(change, _observers.ToArray()));
        if (!_isDispatching)
        {
            DispatchNotifications();
        }
    }

    private void DispatchNotifications()
    {
        _isDispatching = true;
        try
        {
            List<Exception>? failures = null;
            while (_pendingNotifications.TryDequeue(out var notification))
            {
                foreach (var observer in notification.Observers)
                {
                    try
                    {
                        observer.PriceChanged(notification.Change);
                    }
                    catch (Exception exception)
                    {
                        (failures ??= []).Add(exception);
                    }
                }
            }

            if (failures is not null)
            {
                throw new AggregateException("One or more stock observers failed.", failures);
            }
        }
        finally
        {
            _isDispatching = false;
        }
    }

    private sealed record Notification(StockPriceChange Change, IStockObserver[] Observers);
}
