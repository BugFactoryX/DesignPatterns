namespace DesignPatterns.Console.Patterns.Integration.PublisherSubscriber;

public sealed class PublisherSubscriberExample : ISynchronousPatternExample
{
    public string Name => "Publisher-Subscriber";

    public string Description => "Lets a broker deliver events to subscribers interested in a topic.";

    public string Scenario => "Routing shipment and inventory messages";

    public PatternCategory Category => PatternCategory.Integration;

    public void Run(Action<string> writeLine)
    {
        var broker = new TopicBroker();
        broker.Subscribe(MessageTopic.Shipment, message => writeLine($"Warehouse: {message.Text}"));
        broker.Subscribe(MessageTopic.Shipment, message => writeLine($"Customer update: {message.Text}"));
        broker.Subscribe(MessageTopic.Inventory, message => writeLine($"Inventory dashboard: {message.Text}"));

        var desk = new ShippingDesk(broker);
        desk.Dispatch(101);
        broker.Publish(new TopicMessage(MessageTopic.Inventory, "Stock for BOOK changed to 12 units."));
    }
}
