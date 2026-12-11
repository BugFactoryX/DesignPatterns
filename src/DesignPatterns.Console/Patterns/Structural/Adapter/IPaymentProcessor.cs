namespace DesignPatterns.Console.Patterns.Structural.Adapter;

public interface IPaymentProcessor
{
    string Pay(decimal amount);
}
