namespace DesignPatterns.Console.Patterns.Creational.FactoryMethod;

public abstract class NotificationSender
{
    public string Send(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        var notification = CreateNotification();
        return notification.Deliver(message);
    }

    protected abstract INotification CreateNotification();
}
