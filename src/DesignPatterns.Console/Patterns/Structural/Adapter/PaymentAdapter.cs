namespace DesignPatterns.Console.Patterns.Structural.Adapter;

public sealed class PaymentAdapter(LegacyPaymentProvider provider) : IPaymentProcessor
{
    private const int CentsPerEuro = 100;

    public string Pay(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        var cents = amount * CentsPerEuro;
        if (cents != decimal.Truncate(cents))
        {
            throw new ArgumentException("The amount must be expressible in whole cents.", nameof(amount));
        }

        return provider.ChargeInCents(decimal.ToInt32(cents));
    }
}
