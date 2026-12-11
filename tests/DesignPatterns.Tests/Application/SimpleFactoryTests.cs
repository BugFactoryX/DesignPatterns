namespace DesignPatterns.Tests.Application;

public sealed class SimpleFactoryTests
{
    [Theory]
    [InlineData(ReceiptFormat.PlainText, "Order A-100, total 42.50 EUR")]
    [InlineData(ReceiptFormat.Compact, "[A-100] 42.50 EUR")]
    public void TheFormatSelectsTheFormatter(ReceiptFormat format, string expected)
    {
        var formatter = ReceiptFormatterFactory.Create(format);

        var receipt = formatter.Format("A-100", 42.50m);

        Assert.Equal(expected, receipt);
    }

    [Fact]
    public void UnknownFormatsAreRejected()
    {
        const ReceiptFormat unknown = (ReceiptFormat)99;

        var error = Assert.Throws<ArgumentOutOfRangeException>(() => ReceiptFormatterFactory.Create(unknown));

        Assert.Equal("format", error.ParamName);
    }
}
