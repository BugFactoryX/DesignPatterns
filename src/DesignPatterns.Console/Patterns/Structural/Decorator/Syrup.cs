namespace DesignPatterns.Console.Patterns.Structural.Decorator;

public sealed class Syrup(ICoffee coffee) : ICoffee
{
    private const decimal Surcharge = 0.40m;

    public string Description => $"{coffee.Description} + syrup";

    public decimal Cost => coffee.Cost + Surcharge;
}
