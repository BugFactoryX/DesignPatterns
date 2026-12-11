namespace DesignPatterns.Console.Patterns.Application.CQRS;

public sealed class ShipmentStore
{
    private readonly List<RecordShipment> _shipments = [];

    internal RecordShipment? Find(int orderNumber) =>
        _shipments.Find(shipment => shipment.OrderNumber == orderNumber);

    internal bool TryAdd(RecordShipment shipment)
    {
        if (_shipments.Exists(current => current.OrderNumber == shipment.OrderNumber))
        {
            return false;
        }

        _shipments.Add(shipment);
        return true;
    }
}
