namespace DesignPatterns.Tests.Behavioral;

public sealed class VisitorTests
{
    [Fact]
    public void TotalVisitorAppliesADigitalDiscountAndFullPhysicalPrice()
    {
        ICartItem[] cart = [new PhysicalProduct(45m, 1.2m), new DigitalProduct(20m)];
        var visitor = new CartTotalVisitor();

        foreach (var item in cart)
        {
            item.Accept(visitor);
        }

        Assert.Equal(63m, visitor.Total);
    }

    [Fact]
    public void FulfillmentVisitorUsesTheItemTypeToPickTheCalculation()
    {
        ICartItem[] cart = [new PhysicalProduct(45m, 1.2m), new DigitalProduct(20m), new PhysicalProduct(5m, 0.3m)];
        var visitor = new FulfillmentVisitor();

        foreach (var item in cart)
        {
            item.Accept(visitor);
        }

        Assert.Equal(1.5m, visitor.ShippingWeightKg);
        Assert.Equal(1, visitor.Downloads);
    }
}
