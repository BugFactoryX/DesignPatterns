namespace DesignPatterns.Tests.Application;

public sealed class CQRSTests
{
    [Fact]
    public void ACommandChangesStateAndAQueryProjectsIt()
    {
        var store = new ShipmentStore();
        var commands = new ShipmentCommands(store);
        var queries = new ShipmentQueries(store);
        var before = queries.Find(101);

        var recorded = commands.Record(new RecordShipment(101, "Budapest", 2));
        var after = queries.Find(101);

        Assert.Null(before);
        Assert.True(recorded);
        Assert.Equal(new ShipmentSummary(101, "Budapest"), after);
        Assert.Equal(after, queries.Find(101));
    }

    [Fact]
    public void ARejectedDuplicateKeepsTheOriginalShipment()
    {
        var store = new ShipmentStore();
        var commands = new ShipmentCommands(store);
        var queries = new ShipmentQueries(store);
        Assert.True(commands.Record(new RecordShipment(101, "Budapest", 2)));

        var duplicate = commands.Record(new RecordShipment(101, "Szeged", 1));

        Assert.False(duplicate);
        Assert.Equal(new ShipmentSummary(101, "Budapest"), queries.Find(101));
    }

    [Fact]
    public void InvalidCommandsLeaveTheQueryEmpty()
    {
        var store = new ShipmentStore();
        var commands = new ShipmentCommands(store);
        var queries = new ShipmentQueries(store);

        Assert.Throws<ArgumentOutOfRangeException>(() => commands.Record(new RecordShipment(101, "Budapest", 0)));

        Assert.Null(queries.Find(101));
    }
}
