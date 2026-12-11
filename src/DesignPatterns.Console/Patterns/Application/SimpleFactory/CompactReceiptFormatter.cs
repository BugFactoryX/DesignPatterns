namespace DesignPatterns.Console.Patterns.Application.SimpleFactory;

public sealed class CompactReceiptFormatter : IReceiptFormatter
{
    public string Format(string orderNumber, decimal total) =>
        string.Create(CultureInfo.InvariantCulture, $"[{orderNumber}] {total:0.00} EUR");
}
