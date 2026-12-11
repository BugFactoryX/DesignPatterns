namespace DesignPatterns.Console.Patterns.Application.SimpleFactory;

public sealed class PlainTextReceiptFormatter : IReceiptFormatter
{
    public string Format(string orderNumber, decimal total) =>
        string.Create(CultureInfo.InvariantCulture, $"Order {orderNumber}, total {total:0.00} EUR");
}
