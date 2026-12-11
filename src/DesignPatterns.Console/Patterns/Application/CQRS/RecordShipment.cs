namespace DesignPatterns.Console.Patterns.Application.CQRS;

public sealed record RecordShipment(int OrderNumber, string Destination, int PackageCount);
