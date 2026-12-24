namespace DesignPatterns.Console.Patterns.Integration.PublisherSubscriber;

public sealed class TopicBroker
{
    private readonly List<Subscription> _subscriptions = [];

    public void Subscribe(MessageTopic topic, Action<TopicMessage> receive)
    {
        ArgumentNullException.ThrowIfNull(receive);
        if (!Enum.IsDefined(topic))
        {
            throw new ArgumentOutOfRangeException(nameof(topic));
        }

        var subscription = new Subscription(topic, receive);
        if (!_subscriptions.Contains(subscription))
        {
            _subscriptions.Add(subscription);
        }
    }

    public bool Unsubscribe(MessageTopic topic, Action<TopicMessage> receive) =>
        _subscriptions.Remove(new Subscription(topic, receive));

    public void Publish(TopicMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (!Enum.IsDefined(message.Topic))
        {
            throw new ArgumentOutOfRangeException(nameof(message), "The message topic is undefined.");
        }

        var recipients = _subscriptions.Where(subscription => subscription.Topic == message.Topic).ToArray();
        foreach (var recipient in recipients)
        {
            recipient.Receive(message);
        }
    }

    private sealed record Subscription(MessageTopic Topic, Action<TopicMessage> Receive);
}
