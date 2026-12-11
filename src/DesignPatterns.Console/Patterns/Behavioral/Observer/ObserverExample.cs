namespace DesignPatterns.Console.Patterns.Behavioral.Observer;

public sealed class ObserverExample : ISynchronousPatternExample
{
    public string Name => "Observer";

    public string Description => "Notifies subscribed displays when a stock price changes.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Stock price notifications";

    public void Run(Action<string> writeLine)
    {
        var stock = new Stock("ACME", 100m);
        var desk = new PriceDisplay();
        var audit = new PriceDisplay();
        stock.Subscribe(desk);
        stock.Subscribe(audit);

        stock.SetPrice(105m);
        stock.Unsubscribe(audit);
        stock.SetPrice(107.50m);

        PrintUpdates("Desk display", desk);
        PrintUpdates("Audit display", audit);

        void PrintUpdates(string label, PriceDisplay display)
        {
            foreach (var change in display.Updates)
            {
                writeLine(FormattableString.Invariant(
                    $"{label}: {change.Symbol} {change.Previous:0.00} -> {change.Current:0.00}"));
            }
        }
    }
}
