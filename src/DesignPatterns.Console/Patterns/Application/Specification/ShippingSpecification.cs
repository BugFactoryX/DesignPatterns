namespace DesignPatterns.Console.Patterns.Application.Specification;

public sealed class ShippingSpecification(Func<ShippingOrder, bool> isSatisfiedBy)
{
    private readonly Func<ShippingOrder, bool> _isSatisfiedBy =
        isSatisfiedBy ?? throw new ArgumentNullException(nameof(isSatisfiedBy));

    public static ShippingSpecification Paid { get; } = new(order => order.IsPaid);

    public static ShippingSpecification ForRegion(string region)
    {
        ArgumentNullException.ThrowIfNull(region);
        return new ShippingSpecification(order => string.Equals(order.Region, region, StringComparison.OrdinalIgnoreCase));
    }

    public bool IsSatisfiedBy(ShippingOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return _isSatisfiedBy(order);
    }

    public ShippingSpecification And(ShippingSpecification other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new ShippingSpecification(order => IsSatisfiedBy(order) && other.IsSatisfiedBy(order));
    }

    public ShippingSpecification Or(ShippingSpecification other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new ShippingSpecification(order => IsSatisfiedBy(order) || other.IsSatisfiedBy(order));
    }
}
