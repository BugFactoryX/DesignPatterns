namespace DesignPatterns.Console.Patterns.Application.Specification;

public sealed class ShippingSpecification(Func<ShippingOrder, bool> isSatisfiedBy)
{
    public static ShippingSpecification Paid { get; } = new(order => order.IsPaid);

    public static ShippingSpecification ForRegion(string region) =>
        new(order => string.Equals(order.Region, region, StringComparison.OrdinalIgnoreCase));

    public bool IsSatisfiedBy(ShippingOrder order) => isSatisfiedBy(order);

    public ShippingSpecification And(ShippingSpecification other) =>
        new(order => IsSatisfiedBy(order) && other.IsSatisfiedBy(order));

    public ShippingSpecification Or(ShippingSpecification other) =>
        new(order => IsSatisfiedBy(order) || other.IsSatisfiedBy(order));
}
