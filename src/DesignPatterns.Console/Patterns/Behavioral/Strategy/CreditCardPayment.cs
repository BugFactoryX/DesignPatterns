namespace DesignPatterns.Console.Patterns.Behavioral.Strategy;

public sealed class CreditCardPayment : IPaymentStrategy
{
    private const decimal FeeRate = 0.02m;

    public PaymentReceipt Pay(decimal amount)
    {
        var fee = decimal.Round(amount * FeeRate, PaymentReceipt.CurrencyDecimalPlaces, MidpointRounding.AwayFromZero);
        return new PaymentReceipt("Credit Card", amount, fee);
    }
}
