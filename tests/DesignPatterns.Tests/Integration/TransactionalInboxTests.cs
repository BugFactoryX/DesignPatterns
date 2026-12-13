namespace DesignPatterns.Tests.Integration;

public sealed class TransactionalInboxTests
{
    [Fact]
    public void ReceivingTheSameMessageAgainDoesNotDeductStockTwice()
    {
        var inbox = new FulfillmentInbox(availableUnits: 5);
        var message = new FulfillmentMessage(MessageId: 701, Quantity: 2);

        var first = inbox.Process(message);
        var duplicate = inbox.Process(message with { });

        Assert.Equal(InboxOutcome.Applied, first);
        Assert.Equal(InboxOutcome.Duplicate, duplicate);
        Assert.Equal(3, inbox.AvailableUnits);
        Assert.Equal(1, inbox.ProcessedMessages);
    }

    [Fact]
    public void InsufficientStockLeavesTheMessageEligibleAfterRestock()
    {
        var inbox = new FulfillmentInbox(availableUnits: 1);
        var message = new FulfillmentMessage(MessageId: 702, Quantity: 3);

        Assert.Equal(InboxOutcome.InsufficientStock, inbox.Process(message));
        Assert.Equal(1, inbox.AvailableUnits);
        Assert.Equal(0, inbox.ProcessedMessages);

        inbox.Restock(2);
        Assert.Equal(InboxOutcome.Applied, inbox.Process(message));
        Assert.Equal(0, inbox.AvailableUnits);
        Assert.Equal(1, inbox.ProcessedMessages);
    }

    [Fact]
    public void CommitFailureLeavesBothTheStockAndTheMessageUnchanged()
    {
        var rejectCommit = true;
        var inbox = new FulfillmentInbox(availableUnits: 3, () =>
        {
            if (rejectCommit)
            {
                throw new InvalidOperationException("Storage unavailable.");
            }
        });
        var message = new FulfillmentMessage(MessageId: 703, Quantity: 2);

        Assert.Throws<InvalidOperationException>(() => inbox.Process(message));
        Assert.Equal(3, inbox.AvailableUnits);
        Assert.Equal(0, inbox.ProcessedMessages);

        rejectCommit = false;
        Assert.Equal(InboxOutcome.Applied, inbox.Process(message));
        Assert.Equal(1, inbox.AvailableUnits);
        Assert.Equal(1, inbox.ProcessedMessages);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CommitCallbackRejectsNestedWriteAndAllowsRetry(bool restockDuringCommit)
    {
        Action? nestedWrite = null;
        var inbox = new FulfillmentInbox(availableUnits: 5, () => nestedWrite?.Invoke());
        var message = new FulfillmentMessage(MessageId: 704, Quantity: 2);
        var nestedMessage = new FulfillmentMessage(MessageId: 705, Quantity: 1);
        nestedWrite = () =>
        {
            nestedWrite = null;
            if (restockDuringCommit)
            {
                inbox.Restock(10);
            }
            else
            {
                var nestedOutcome = inbox.Process(nestedMessage);
                Assert.Equal(InboxOutcome.Applied, nestedOutcome);
            }
        };

        Assert.Throws<InvalidOperationException>(() => inbox.Process(message));

        Assert.Equal(5, inbox.AvailableUnits);
        Assert.Equal(0, inbox.ProcessedMessages);

        var retry = inbox.Process(message);

        Assert.Equal(InboxOutcome.Applied, retry);
        Assert.Equal(3, inbox.AvailableUnits);
        Assert.Equal(1, inbox.ProcessedMessages);
    }

    [Fact]
    public void CommitCallbackCanProcessAMessageInAnotherInbox()
    {
        var message = new FulfillmentMessage(MessageId: 704, Quantity: 2);
        var otherInbox = new FulfillmentInbox(availableUnits: 5);
        InboxOutcome? otherOutcome = null;
        var inbox = new FulfillmentInbox(availableUnits: 4, () => otherOutcome = otherInbox.Process(message));

        var outcome = inbox.Process(message);

        Assert.Equal(InboxOutcome.Applied, outcome);
        Assert.Equal(InboxOutcome.Applied, otherOutcome);
        Assert.Equal(2, inbox.AvailableUnits);
        Assert.Equal(1, inbox.ProcessedMessages);
        Assert.Equal(3, otherInbox.AvailableUnits);
        Assert.Equal(1, otherInbox.ProcessedMessages);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(701, 0)]
    public void InvalidMessagesLeaveTheInboxUnchanged(int messageId, int quantity)
    {
        var inbox = new FulfillmentInbox(availableUnits: 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => inbox.Process(new FulfillmentMessage(messageId, quantity)));

        Assert.Equal(5, inbox.AvailableUnits);
        Assert.Equal(0, inbox.ProcessedMessages);
    }

    [Fact]
    public void EqualPayloadsWithDifferentIdsRepresentDistinctMessages()
    {
        var inbox = new FulfillmentInbox(availableUnits: 3);
        var first = new FulfillmentMessage(MessageId: 701, Quantity: 1);
        var second = first with { MessageId = 702 };

        Assert.Equal(InboxOutcome.Applied, inbox.Process(first));
        Assert.Equal(InboxOutcome.Applied, inbox.Process(second));

        Assert.Equal(1, inbox.AvailableUnits);
        Assert.Equal(2, inbox.ProcessedMessages);
    }
}
