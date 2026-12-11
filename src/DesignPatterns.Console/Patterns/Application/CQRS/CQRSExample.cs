namespace DesignPatterns.Console.Patterns.Application.CQRS;

public sealed class CQRSExample : ISynchronousPatternExample
{
    public string Name => "CQRS";

    public string Description => "Record a shipment through a command and read it through a separate query.";

    public string Scenario => "Recording and viewing a shipment";

    public PatternCategory Category => PatternCategory.Application;

    public void Run(Action<string> writeLine)
    {
        var store = new ShipmentStore();
        var commands = new ShipmentCommands(store);
        var queries = new ShipmentQueries(store);
        const int orderNumber = 101;

        writeLine($"Before command: {queries.Find(orderNumber)?.Destination ?? "no shipment"}");
        var recorded = commands.Record(new RecordShipment(orderNumber, "Budapest", PackageCount: 2));
        writeLine($"Shipment recorded: {recorded}");

        if (queries.Find(orderNumber) is { } summary)
        {
            writeLine($"Read view: order {summary.OrderNumber}, destination {summary.Destination}");
        }
    }
}
