namespace DesignPatterns.Tests.Application;

public sealed class ResultTests
{
    [Fact]
    public void AcceptedOrdersReturnTheirQuantityAndUpdateStock()
    {
        var stock = new OrderStock(5);

        var result = stock.PlaceOrder(2);

        Assert.Equal(2, result.AcceptedQuantity);
        Assert.Null(result.Rejection);
        Assert.Equal(3, stock.AvailableUnits);
    }

    [Theory]
    [InlineData(0, OrderRejection.NonPositiveQuantity)]
    [InlineData(-1, OrderRejection.NonPositiveQuantity)]
    [InlineData(6, OrderRejection.InsufficientStock)]
    public void RejectedOrdersReturnTheirReasonAndLeaveStockUnchanged(int quantity, OrderRejection reason)
    {
        var stock = new OrderStock(5);

        var result = stock.PlaceOrder(quantity);

        Assert.Null(result.AcceptedQuantity);
        Assert.Equal(reason, result.Rejection);
        Assert.Equal(5, stock.AvailableUnits);
    }
}
