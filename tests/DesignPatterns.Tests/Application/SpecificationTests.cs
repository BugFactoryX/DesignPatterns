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

    [Fact]
    public void MissingOrderIsRejectedBeforeThePredicateRuns()
    {
        var evaluations = 0;
        var rule = new ShippingSpecification(order =>
        {
            evaluations++;
            return order.IsPaid;
        });

        var exception = Assert.Throws<ArgumentNullException>(() => rule.IsSatisfiedBy(null!));

        Assert.Equal("order", exception.ParamName);
        Assert.Equal(0, evaluations);
    }

    [Fact]
    public void SpecificationRejectsAMissingPredicateAtConstruction()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new ShippingSpecification(null!));

        Assert.Equal("isSatisfiedBy", exception.ParamName);
    }

    [Fact]
    public void RegionRuleRejectsAMissingRegionAtConstruction()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => ShippingSpecification.ForRegion(null!));

        Assert.Equal("region", exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CompositionRejectsAMissingRuleBeforeEvaluatingAnOrder(bool useAnd)
    {
        var paid = ShippingSpecification.Paid;

        var exception = Assert.Throws<ArgumentNullException>(() => useAnd ? paid.And(null!) : paid.Or(null!));

        Assert.Equal("other", exception.ParamName);
        Assert.True(paid.IsSatisfiedBy(new ShippingOrder(101, "Central", true)));
    }
}
