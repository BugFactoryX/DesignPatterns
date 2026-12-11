namespace DesignPatterns.Console.Patterns.Behavioral.Strategy;

public sealed record PaymentReceipt(string Method, decimal Amount, decimal Fee)
{
    internal const int CurrencyDecimalPlaces = 2;

    public decimal Total => Amount + Fee;
}
