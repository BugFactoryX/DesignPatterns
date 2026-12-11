namespace DesignPatterns.Console.Patterns.Application.CQRS;

public sealed class ShipmentQueries(ShipmentStore store)
{
    public ShipmentSummary? Find(int orderNumber) => store.Find(orderNumber) is { } shipment
        ? new ShipmentSummary(shipment.OrderNumber, shipment.Destination)
        : null;
}
