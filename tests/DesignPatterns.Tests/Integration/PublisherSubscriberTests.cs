namespace DesignPatterns.Tests.Integration;

public sealed class PublisherSubscriberTests
{
    [Fact]
    public void ShipmentMessagesReachAllMatchingSubscribersThroughTheBroker()
    {
        var broker = new TopicBroker();
        var warehouse = new List<TopicMessage>();
        var customer = new List<TopicMessage>();
        var inventory = new List<TopicMessage>();
        broker.Subscribe(MessageTopic.Shipment, warehouse.Add);
        broker.Subscribe(MessageTopic.Shipment, customer.Add);
        broker.Subscribe(MessageTopic.Inventory, inventory.Add);
        var desk = new ShippingDesk(broker);

        desk.Dispatch(101);
        var stockUpdate = new TopicMessage(MessageTopic.Inventory, "Stock changed.");
        broker.Publish(stockUpdate);

        var dispatched = new TopicMessage(MessageTopic.Shipment, "Order 101 was dispatched.");
        Assert.Equal(dispatched, Assert.Single(warehouse));
        Assert.Equal(dispatched, Assert.Single(customer));
        Assert.Equal(stockUpdate, Assert.Single(inventory));
    }

    [Fact]
    public void DuplicateSubscriptionsDoNotDuplicateDeliveryAndCanBeRemoved()
    {
        var broker = new TopicBroker();
        var received = new List<TopicMessage>();
        broker.Subscribe(MessageTopic.Shipment, received.Add);
        broker.Subscribe(MessageTopic.Shipment, received.Add);
        var first = new TopicMessage(MessageTopic.Shipment, "First shipment.");

        broker.Publish(first);
        var removed = broker.Unsubscribe(MessageTopic.Shipment, received.Add);
        broker.Publish(new TopicMessage(MessageTopic.Shipment, "Second shipment."));

        Assert.True(removed);
        Assert.Equal(first, Assert.Single(received));
    }

    [Fact]
    public void NewSubscriptionsAffectTheNextMessage()
    {
        var broker = new TopicBroker();
        var laterReceiver = new List<TopicMessage>();
        broker.Subscribe(MessageTopic.Shipment, message => broker.Subscribe(message.Topic, laterReceiver.Add));
        var nextMessage = new TopicMessage(MessageTopic.Shipment, "Second shipment.");

        broker.Publish(new TopicMessage(MessageTopic.Shipment, "First shipment."));
        broker.Publish(nextMessage);

        Assert.Equal(nextMessage, Assert.Single(laterReceiver));
    }
}
