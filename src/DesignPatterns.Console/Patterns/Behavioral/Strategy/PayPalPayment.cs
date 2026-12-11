namespace DesignPatterns.Console.Patterns.Behavioral.Strategy;

public sealed class PayPalPayment : IPaymentStrategy
{
    private const decimal FeeRate = 0.03m;
    private const decimal FixedFee = 0.30m;

    public PaymentReceipt Pay(decimal amount)
    {
        var fee = decimal.Round(amount * FeeRate + FixedFee, PaymentReceipt.CurrencyDecimalPlaces, MidpointRounding.AwayFromZero);
        return new PaymentReceipt("PayPal", amount, fee);
    }
}
