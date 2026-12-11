namespace DesignPatterns.Console.Patterns.Creational.FactoryMethod;

public sealed class SmsSender : NotificationSender
{
    protected override INotification CreateNotification() => new SmsNotification();
}
