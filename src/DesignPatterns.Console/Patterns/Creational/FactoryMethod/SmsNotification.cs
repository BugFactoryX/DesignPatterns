namespace DesignPatterns.Console.Patterns.Creational.FactoryMethod;

public sealed class SmsNotification : INotification
{
    public string Deliver(string message) => $"SMS delivered: {message}";
}
