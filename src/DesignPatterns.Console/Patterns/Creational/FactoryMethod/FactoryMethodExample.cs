namespace DesignPatterns.Console.Patterns.Creational.FactoryMethod;

public sealed class FactoryMethodExample : ISynchronousPatternExample
{
    public string Name => "Factory Method";

    public string Description => "Lets creator subclasses choose the product used by a shared workflow.";

    public PatternCategory Category => PatternCategory.Creational;

    public string Scenario => "Notification delivery";

    public void Run(Action<string> writeLine)
    {
        NotificationSender[] senders = [new EmailSender(), new SmsSender()];
        foreach (var sender in senders)
        {
            writeLine(sender.Send("Your order is ready."));
        }
    }
}
