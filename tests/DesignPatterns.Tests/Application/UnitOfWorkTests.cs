namespace DesignPatterns.Tests.Application;

public sealed class UnitOfWorkTests
{
    [Fact]
    public void CommitMakesBothOrdersAndTheStockChangeVisibleTogether()
    {
        var store = new OrderStore(10);
        var work = new OrderUnitOfWork(store);
        var first = new StockOrder(101, 3);
        var second = new StockOrder(102, 2);
        work.Stage(first);
        work.Stage(second);
        var before = store.Orders;
        var availableBefore = store.AvailableUnits;

        var committed = work.Commit();

        Assert.True(committed);
        Assert.Empty(before);
        Assert.Equal(10, availableBefore);
        Assert.Equal(new[] { first, second }, store.Orders);
        Assert.Equal(5, store.AvailableUnits);
    }

    [Fact]
    public void RollbackDiscardsStagedOrders()
    {
        var store = new OrderStore(10);
        var work = new OrderUnitOfWork(store);
        work.Stage(new StockOrder(101, 3));

        work.Rollback();
        var committed = work.Commit();

        Assert.True(committed);
        Assert.Empty(store.Orders);
        Assert.Equal(10, store.AvailableUnits);
    }

    [Theory]
    [InlineData(102, 8)]
    [InlineData(101, 2)]
    public void RejectingAnyOrderLeavesTheEntireBatchUncommitted(int number, int quantity)
    {
        var store = new OrderStore(10);
        var work = new OrderUnitOfWork(store);
        work.Stage(new StockOrder(101, 3));
        work.Stage(new StockOrder(number, quantity));

        var committed = work.Commit();

        Assert.False(committed);
        Assert.Empty(store.Orders);
        Assert.Equal(10, store.AvailableUnits);
    }
}
