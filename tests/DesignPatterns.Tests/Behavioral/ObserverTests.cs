namespace DesignPatterns.Tests.Behavioral;

public sealed class ObserverTests
{
    [Fact]
    public void BothDisplaysReceiveChangesUntilOneUnsubscribes()
    {
        var stock = new Stock("ACME", 100m);
        var desk = new PriceDisplay();
        var audit = new PriceDisplay();
        stock.Subscribe(desk);
        stock.Subscribe(audit);

        stock.SetPrice(105m);
        stock.Unsubscribe(audit);
        stock.SetPrice(107.50m);

        Assert.Equal([new StockPriceChange("ACME", 100m, 105m), new StockPriceChange("ACME", 105m, 107.50m)], desk.Updates);
        Assert.Equal(new StockPriceChange("ACME", 100m, 105m), Assert.Single(audit.Updates));
    }

    [Fact]
    public void DuplicateSubscriptionsAndUnchangedPricesProduceNoExtraUpdates()
    {
        var stock = new Stock("ACME", 100m);
        var display = new PriceDisplay();
        stock.Subscribe(display);
        stock.Subscribe(display);

        stock.SetPrice(100m);
        stock.SetPrice(105m);
        stock.SetPrice(105m);

        Assert.Equal(new StockPriceChange("ACME", 100m, 105m), Assert.Single(display.Updates));
    }

    [Fact]
    public void ReentrantChangesReachBothObserversOnceInTheOrderTheyWereAccepted()
    {
        var stock = new Stock("ACME", 90m);
        var repricingDisplay = new PriceDisplay();
        var otherDisplay = new PriceDisplay();
        stock.Subscribe(new CallbackObserver(change =>
        {
            repricingDisplay.PriceChanged(change);
            if (change.Current == 100m)
            {
                stock.SetPrice(110m);
                stock.SetPrice(110m);
            }
            else if (change.Current == 110m)
            {
                stock.SetPrice(120m);
            }
        }));
        stock.Subscribe(otherDisplay);

        stock.SetPrice(100m);

        StockPriceChange[] expected = [
            new("ACME", 90m, 100m), new("ACME", 100m, 110m), new("ACME", 110m, 120m)
        ];
        Assert.Equal(expected, repricingDisplay.Updates);
        Assert.Equal(expected, otherDisplay.Updates);
        Assert.Equal(120m, stock.Price);
    }

    [Fact]
    public void SubscriptionChangesOnlyAffectPriceChangesAcceptedAfterThem()
    {
        var stock = new Stock("ACME", 90m);
        var removed = new PriceDisplay();
        var added = new PriceDisplay();
        stock.Subscribe(new CallbackObserver(change =>
        {
            if (change.Current == 100m)
            {
                stock.SetPrice(110m);
                stock.Unsubscribe(removed);
                stock.Subscribe(added);
                stock.SetPrice(120m);
            }
        }));
        stock.Subscribe(removed);

        stock.SetPrice(100m);

        Assert.Equal([new StockPriceChange("ACME", 90m, 100m), new StockPriceChange("ACME", 100m, 110m)], removed.Updates);
        Assert.Equal(new StockPriceChange("ACME", 110m, 120m), Assert.Single(added.Updates));
    }

    [Fact]
    public void CallbackFailuresAreReportedAfterDeliveryAndTheNextChangeStillWorks()
    {
        var stock = new Stock("ACME", 90m);
        var display = new PriceDisplay();
        var firstFailure = new InvalidOperationException("The first callback failed.");
        var secondFailure = new InvalidOperationException("The second callback failed.");
        stock.Subscribe(new CallbackObserver(change =>
        {
            if (change.Current == 100m)
            {
                stock.SetPrice(110m);
                throw firstFailure;
            }

            if (change.Current == 110m)
            {
                throw secondFailure;
            }
        }));
        stock.Subscribe(display);

        var exception = Assert.Throws<AggregateException>(() => stock.SetPrice(100m));
        stock.SetPrice(120m);

        Assert.Collection(exception.InnerExceptions,
            failure => Assert.Same(firstFailure, failure),
            failure => Assert.Same(secondFailure, failure));
        Assert.Equal([
            new StockPriceChange("ACME", 90m, 100m),
            new StockPriceChange("ACME", 100m, 110m),
            new StockPriceChange("ACME", 110m, 120m)
        ], display.Updates);
        Assert.Equal(120m, stock.Price);
    }

    private sealed class CallbackObserver(Action<StockPriceChange> onChange) : IStockObserver
    {
        public void PriceChanged(StockPriceChange change) => onChange(change);
    }
}
