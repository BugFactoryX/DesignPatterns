namespace DesignPatterns.Console.Patterns.Application.CQRS;

public sealed class ShipmentCommands(ShipmentStore store)
{
    public bool Record(RecordShipment command)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(command.OrderNumber);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(command.PackageCount);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.Destination);
        return store.TryAdd(command);
    }
}
