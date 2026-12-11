namespace DesignPatterns.Console.Patterns.Behavioral.Visitor;

public sealed class CartTotalVisitor : ICartVisitor
{
    private const decimal DigitalPriceMultiplier = 0.90m;
    private const int CurrencyDecimalPlaces = 2;

    public decimal Total { get; private set; }

    public void Visit(PhysicalProduct product) => Total += product.Price;

    public void Visit(DigitalProduct product)
    {
        Total += decimal.Round(product.Price * DigitalPriceMultiplier, CurrencyDecimalPlaces, MidpointRounding.AwayFromZero);
    }
}
