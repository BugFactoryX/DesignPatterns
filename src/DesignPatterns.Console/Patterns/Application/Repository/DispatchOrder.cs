namespace DesignPatterns.Console.Patterns.Application.Repository;

public sealed record DispatchOrder(int Number, string Destination, bool ReadyToShip = false);
