namespace DesignPatterns.Console.Patterns.Behavioral.Strategy;

public sealed class BankTransferPayment : IPaymentStrategy
{
    private const decimal FixedFee = 1m;

    public PaymentReceipt Pay(decimal amount) => new("Bank Transfer", amount, FixedFee);
}
