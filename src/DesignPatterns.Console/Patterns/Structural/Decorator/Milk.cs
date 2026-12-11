namespace DesignPatterns.Console.Patterns.Structural.Decorator;

public sealed class Milk(ICoffee coffee) : ICoffee
{
    private const decimal Surcharge = 0.50m;

    public string Description => $"{coffee.Description} + milk";

    public decimal Cost => coffee.Cost + Surcharge;
}
