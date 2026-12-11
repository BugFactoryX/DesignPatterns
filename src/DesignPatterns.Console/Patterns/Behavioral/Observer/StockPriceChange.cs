namespace DesignPatterns.Console.Patterns.Behavioral.Observer;

public sealed record StockPriceChange(string Symbol, decimal Previous, decimal Current);
