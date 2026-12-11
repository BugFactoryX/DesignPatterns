namespace DesignPatterns.Tests.Application;

public sealed class RepositoryTests
{
    [Fact]
    public void DispatchUpdatesTheStoredOrderByItsIdentity()
    {
        var repository = new InMemoryOrderRepository();
        var original = new DispatchOrder(101, "Budapest");
        repository.Save(original);
        var dispatch = new OrderDispatch(repository);

        var result = dispatch.MarkReady(original.Number);

        Assert.Equal(original with { ReadyToShip = true }, result);
        Assert.Equal(result, repository.Find(original.Number));
        Assert.False(original.ReadyToShip);
    }

    [Fact]
    public void LookingUpAMissingOrderLeavesOtherOrdersAlone()
    {
        var repository = new InMemoryOrderRepository();
        var existing = new DispatchOrder(101, "Budapest");
        repository.Save(existing);
        var dispatch = new OrderDispatch(repository);

        var missing = dispatch.MarkReady(404);

        Assert.Null(missing);
        Assert.Null(repository.Find(404));
        Assert.Equal(existing, repository.Find(existing.Number));
    }

    [Fact]
    public void SavingAnExistingIdentityReplacesItsStoredDetails()
    {
        var repository = new InMemoryOrderRepository();
        var first = new DispatchOrder(101, "Budapest");
        var second = new DispatchOrder(102, "Szeged");
        repository.Save(first);
        repository.Save(second);
        var moved = first with { Destination = "Pécs" };

        repository.Save(moved);

        Assert.Equal(moved, repository.Find(first.Number));
        Assert.Equal(second, repository.Find(second.Number));
    }
}
