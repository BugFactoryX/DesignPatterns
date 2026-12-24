namespace DesignPatterns.Console.Patterns.Behavioral.Strategy;

public sealed class PaymentContext(IPaymentStrategy strategy)
{
    private IPaymentStrategy _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));

    public void SetStrategy(IPaymentStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        _strategy = strategy;
    }

    public PaymentReceipt Pay(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return _strategy.Pay(amount);
    }
}
