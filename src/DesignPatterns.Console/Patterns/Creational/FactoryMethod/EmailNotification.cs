namespace DesignPatterns.Console.Patterns.Creational.FactoryMethod;

public sealed class EmailNotification : INotification
{
    public string Deliver(string message) => $"Email delivered: {message}";
}
