namespace DesignPatterns.Tests.Integration;

public sealed class TransactionalOutboxTests
{
    private static readonly OutboxOrder Order = new(204, "Budapest");
    private const int MessageId = 701;

    [Fact]
    public void CommitFailureExposesNeitherTheOrderNorTheMessageAndTheOrderCanBeRetried()
    {
        var rejectCommit = true;
        var store = new OrderOutboxStore(() =>
        {
            if (rejectCommit)
            {
                throw new InvalidOperationException("Storage unavailable.");
            }
        });

        Assert.Throws<InvalidOperationException>(() => store.SaveOrder(Order, MessageId));
        Assert.Empty(store.Orders);
        Assert.Empty(store.PendingMessages);

        rejectCommit = false;
        store.SaveOrder(Order, MessageId);

        Assert.Equal(Order, Assert.Single(store.Orders));
        Assert.Equal(new OrderPlaced(MessageId, Order.Number, Order.Destination), Assert.Single(store.PendingMessages));
    }

    [Fact]
    public void PublicationFailureLeavesTheMessagePendingUntilARetrySucceeds()
    {
        var store = new OrderOutboxStore();
        store.SaveOrder(Order, MessageId);
        var deliveries = new List<OrderPlaced>();
        var failingRelay = new OutboxRelay(store, _ => throw new InvalidOperationException("Publisher unavailable."));

        Assert.Throws<InvalidOperationException>(failingRelay.PublishPending);
        var pending = Assert.Single(store.PendingMessages);

        var relay = new OutboxRelay(store, deliveries.Add);
        relay.PublishPending();
        relay.PublishPending();

        Assert.Equal(pending, Assert.Single(deliveries));
        Assert.Empty(store.PendingMessages);
        Assert.Equal(Order, Assert.Single(store.Orders));
    }

    [Fact]
    public void MarkerFailureAfterPublicationCanRedeliverTheSameMessage()
    {
        var rejectCommit = false;
        var store = new OrderOutboxStore(() =>
        {
            if (rejectCommit)
            {
                throw new InvalidOperationException("Status save failed.");
            }
        });
        store.SaveOrder(Order, MessageId);
        var deliveries = new List<OrderPlaced>();
        var relay = new OutboxRelay(store, deliveries.Add);

        rejectCommit = true;
        Assert.Throws<InvalidOperationException>(relay.PublishPending);
        Assert.Equal(MessageId, Assert.Single(deliveries).MessageId);
        Assert.Equal(MessageId, Assert.Single(store.PendingMessages).MessageId);

        rejectCommit = false;
        relay.PublishPending();

        Assert.Equal(2, deliveries.Count);
        Assert.Equal(deliveries[0], deliveries[1]);
        Assert.Empty(store.PendingMessages);
    }

    [Fact]
    public void AMessageIdCannotBeReusedAfterPublication()
    {
        var store = new OrderOutboxStore();
        store.SaveOrder(Order, MessageId);
        var deliveries = new List<OrderPlaced>();
        new OutboxRelay(store, deliveries.Add).PublishPending();

        Assert.Throws<InvalidOperationException>(
            () => store.SaveOrder(Order with { Number = Order.Number + 1 }, MessageId));

        Assert.Equal(MessageId, Assert.Single(deliveries).MessageId);
        Assert.Equal(Order, Assert.Single(store.Orders));
        Assert.Empty(store.PendingMessages);
    }

    [Fact]
    public void AnInvalidMessageIdCannotCreateAnOrder()
    {
        var store = new OrderOutboxStore();

        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => store.SaveOrder(Order, 0));

        Assert.Equal("messageId", failure.ParamName);
        Assert.Empty(store.Orders);
        Assert.Empty(store.PendingMessages);
    }
}
