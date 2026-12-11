namespace DesignPatterns.Console.Patterns.Behavioral.Strategy;

public interface IPaymentStrategy
{
    PaymentReceipt Pay(decimal amount);
}
