namespace DesignPatterns.Console.Patterns.Integration.PublisherSubscriber;

public sealed record TopicMessage(MessageTopic Topic, string Text);
