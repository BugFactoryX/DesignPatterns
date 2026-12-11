namespace DesignPatterns.Console.Patterns.Application.SimpleFactory;

public interface IReceiptFormatter
{
    string Format(string orderNumber, decimal total);
}
