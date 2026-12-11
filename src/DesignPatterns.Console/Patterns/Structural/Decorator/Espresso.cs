namespace DesignPatterns.Console.Patterns.Structural.Decorator;

public sealed class Espresso : ICoffee
{
    public string Description => "Espresso";

    public decimal Cost => 2.00m;
}
