namespace DesignPatterns.Tests.Application;

public sealed class SpecificationTests
{
    [Theory]
    [InlineData("Central", true, true, true)]
    [InlineData("Central", false, false, true)]
    [InlineData("North", true, false, true)]
    [InlineData("North", false, false, false)]
    public void AndAndOrCombineTheSameReusableConditions(string region, bool isPaid, bool andMatches, bool orMatches)
    {
        var central = ShippingSpecification.ForRegion("central");
        var paid = ShippingSpecification.Paid;
        var order = new ShippingOrder(101, region, isPaid);

        var matchesBoth = paid.And(central).IsSatisfiedBy(order);
        var matchesEither = paid.Or(central).IsSatisfiedBy(order);

        Assert.Equal(andMatches, matchesBoth);
        Assert.Equal(orMatches, matchesEither);
    }

    [Fact]
    public void AComposedRuleFiltersASetOfOrders()
    {
        ShippingOrder[] orders = [new(101, "Central", true), new(102, "Central", false), new(103, "North", true)];
        var eligible = ShippingSpecification.Paid.And(ShippingSpecification.ForRegion("Central"));

        var match = Assert.Single(orders, eligible.IsSatisfiedBy);

        Assert.Equal(101, match.Number);
    }
}
