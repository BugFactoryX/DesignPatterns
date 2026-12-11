namespace DesignPatterns.Console.Patterns.Integration.PublisherSubscriber;

public sealed class ShippingDesk(TopicBroker broker)
{
    public void Dispatch(int orderNumber)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(orderNumber);
        broker.Publish(new TopicMessage(MessageTopic.Shipment, $"Order {orderNumber} was dispatched."));
    }
}
