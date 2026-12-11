namespace DesignPatterns.Tests.Behavioral;

public sealed class StrategyTests
{
    [Fact]
    public void RuntimeSwitchingChangesThePaymentAlgorithm()
    {
        var context = new PaymentContext(new CreditCardPayment());

        var card = context.Pay(100m);
        context.SetStrategy(new PayPalPayment());
        var payPal = context.Pay(100m);
        context.SetStrategy(new BankTransferPayment());
        var transfer = context.Pay(100m);

        Assert.Equal(new PaymentReceipt("Credit Card", 100m, 2.00m), card);
        Assert.Equal(new PaymentReceipt("PayPal", 100m, 3.30m), payPal);
        Assert.Equal(new PaymentReceipt("Bank Transfer", 100m, 1.00m), transfer);
        Assert.Equal(103.30m, payPal.Total);
    }

    [Fact]
    public void ContextRejectsNonPositivePayments()
    {
        var context = new PaymentContext(new CreditCardPayment());

        Assert.Throws<ArgumentOutOfRangeException>(() => context.Pay(0m));
    }
}
