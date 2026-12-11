namespace DesignPatterns.Console.Patterns.Application.SimpleFactory;

public static class ReceiptFormatterFactory
{
    public static IReceiptFormatter Create(ReceiptFormat format) => format switch
    {
        ReceiptFormat.PlainText => new PlainTextReceiptFormatter(),
        ReceiptFormat.Compact => new CompactReceiptFormatter(),
        _ => throw new ArgumentOutOfRangeException(nameof(format))
    };
}
