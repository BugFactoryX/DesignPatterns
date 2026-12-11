namespace DesignPatterns.Console.Patterns.Creational.FactoryMethod;

public sealed class EmailSender : NotificationSender
{
    protected override INotification CreateNotification() => new EmailNotification();
}
