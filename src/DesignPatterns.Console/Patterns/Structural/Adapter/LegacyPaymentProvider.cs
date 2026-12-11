namespace DesignPatterns.Console.Patterns.Structural.Adapter;

public sealed class LegacyPaymentProvider
{
    public int TotalChargedInCents { get; private set; }

    public string ChargeInCents(int cents)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cents);
        TotalChargedInCents = checked(TotalChargedInCents + cents);
        return $"Legacy provider charged {cents} cents.";
    }
}
