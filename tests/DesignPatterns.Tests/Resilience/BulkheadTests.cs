namespace DesignPatterns.Tests.Resilience;

public sealed class BulkheadTests
{
    [Fact]
    public async Task SaturatedInventoryRejectsAnExtraRequestWhileBillingRunsAndSlotsBecomeReusableAsync()
    {
        using var inventory = new ServiceBulkhead(capacity: 2);
        using var billing = new ServiceBulkhead(capacity: 1);
        var releaseInventory = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var requestsStarted = 0;
        var first = inventory.TryRunAsync(WaitForInventoryAsync, CancellationToken.None);
        var second = inventory.TryRunAsync(WaitForInventoryAsync, CancellationToken.None);

        try
        {
            Assert.Equal(2, requestsStarted);
            Assert.False(first.IsCompleted);
            Assert.False(second.IsCompleted);
            Assert.False(await inventory.TryRunAsync(_ =>
            {
                requestsStarted++;
                return Task.CompletedTask;
            }, CancellationToken.None));
            Assert.Equal(2, requestsStarted);
            Assert.True(await billing.TryRunAsync(_ => Task.CompletedTask, CancellationToken.None));
        }
        finally
        {
            releaseInventory.SetResult();
            var results = await Task.WhenAll(first, second);
            Assert.All(results, admitted => Assert.True(admitted));
        }

        Assert.True(await inventory.TryRunAsync(_ => Task.CompletedTask, CancellationToken.None));

        Task WaitForInventoryAsync(CancellationToken cancellationToken)
        {
            requestsStarted++;
            return releaseInventory.Task.WaitAsync(cancellationToken);
        }
    }

    [Fact]
    public async Task AnOperationFailurePropagatesAndFreesItsSlotAsync()
    {
        using var bulkhead = new ServiceBulkhead(capacity: 1);
        var operationFailure = new InvalidOperationException("Inventory refused the request.");

        var failure = await Assert.ThrowsAsync<InvalidOperationException>(
            () => bulkhead.TryRunAsync(_ => Task.FromException(operationFailure), CancellationToken.None));

        Assert.Same(operationFailure, failure);
        Assert.True(await bulkhead.TryRunAsync(_ => Task.CompletedTask, CancellationToken.None));
    }

    [Fact]
    public async Task CancellationDuringAnOperationPropagatesAndFreesItsSlotAsync()
    {
        using var bulkhead = new ServiceBulkhead(capacity: 1);
        using var caller = new CancellationTokenSource();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var operation = bulkhead.TryRunAsync(token => pending.Task.WaitAsync(token), caller.Token);

        await caller.CancelAsync();

        try
        {
            var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => operation);
            Assert.Equal(caller.Token, cancellation.CancellationToken);
        }
        finally
        {
            pending.SetResult();
        }

        Assert.True(await bulkhead.TryRunAsync(_ => Task.CompletedTask, CancellationToken.None));
    }

    [Fact]
    public async Task CancellationBeforeAdmissionSkipsTheOperationAndPreservesCapacityAsync()
    {
        using var bulkhead = new ServiceBulkhead(capacity: 1);
        using var caller = new CancellationTokenSource();
        await caller.CancelAsync();

        var cancellation = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => bulkhead.TryRunAsync(
            _ => throw new InvalidOperationException("A cancelled request must never enter."), caller.Token));

        Assert.Equal(caller.Token, cancellation.CancellationToken);
        Assert.True(await bulkhead.TryRunAsync(_ => Task.CompletedTask, CancellationToken.None));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CapacityMustBePositive(int capacity)
    {
        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => new ServiceBulkhead(capacity));

        Assert.Equal("capacity", failure.ParamName);
    }
}
