namespace DesignPatterns.Console.Patterns.Behavioral.Strategy;

public sealed class StrategyExample : ISynchronousPatternExample
{
    public string Name => "Strategy";

    public string Description => "Switches how payment fees are calculated while keeping checkout the same.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Payment processing";

    public void Run(Action<string> writeLine)
    {
        var context = new PaymentContext(new CreditCardPayment());
        PrintReceipt(context.Pay(100m));

        writeLine("Changing strategy...");
        context.SetStrategy(new PayPalPayment());
        PrintReceipt(context.Pay(100m));

        writeLine("Changing strategy...");
        context.SetStrategy(new BankTransferPayment());
        PrintReceipt(context.Pay(100m));

        void PrintReceipt(PaymentReceipt receipt)
        {
            writeLine($"Payment strategy: {receipt.Method}");
            writeLine(FormattableString.Invariant($"Amount: {receipt.Amount:0.00} EUR"));
            writeLine(FormattableString.Invariant($"Fee: {receipt.Fee:0.00} EUR"));
            writeLine(FormattableString.Invariant($"Total charged (simulated): {receipt.Total:0.00} EUR"));
        }
    }
}
