namespace DesignPatterns.Tests.Behavioral;

public sealed class StateTests
{
    [Fact]
    public void PayingThenShippingTransitionsTheOrder()
    {
        var order = new Order();

        Assert.Equal(OrderStatus.Pending, order.Status);
        order.Pay();
        Assert.Equal(OrderStatus.Paid, order.Status);
        order.Ship();

        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public void ShippingBeforePaymentLeavesTheOrderPending()
    {
        var order = new Order();

        Assert.Throws<InvalidOperationException>(() => order.Ship());
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void CancellingAPendingOrderPreventsLaterPayment()
    {
        var order = new Order();

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Throws<InvalidOperationException>(() => order.Pay());
    }

    [Fact]
    public void ShippedOrderRejectsCancellation()
    {
        var order = new Order();
        order.Pay();
        order.Ship();

        Assert.Throws<InvalidOperationException>(() => order.Cancel());
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }
}
