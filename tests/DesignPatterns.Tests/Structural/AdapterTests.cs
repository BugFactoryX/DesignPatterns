namespace DesignPatterns.Tests.Structural;

public sealed class AdapterTests
{
    [Fact]
    public void PayTranslatesEurosIntoWholeCentsAndDelegates()
    {
        var provider = new LegacyPaymentProvider();
        IPaymentProcessor payments = new PaymentAdapter(provider);

        var receipt = payments.Pay(12.50m);

        Assert.Equal("Legacy provider charged 1250 cents.", receipt);
        Assert.Equal(1250, provider.TotalChargedInCents);
    }

    [Fact]
    public void SubCentAmountsAreRejectedBeforeTheProviderIsCalled()
    {
        var provider = new LegacyPaymentProvider();
        IPaymentProcessor payments = new PaymentAdapter(provider);

        Assert.Throws<ArgumentException>(() => payments.Pay(1.001m));
        Assert.Equal(0, provider.TotalChargedInCents);
    }
}
