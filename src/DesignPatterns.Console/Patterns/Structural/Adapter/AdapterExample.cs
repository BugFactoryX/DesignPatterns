namespace DesignPatterns.Console.Patterns.Structural.Adapter;

public sealed class AdapterExample : ISynchronousPatternExample
{
    public string Name => "Adapter";

    public string Description => "Translates a payment contract into the interface of a legacy provider.";

    public PatternCategory Category => PatternCategory.Structural;

    public string Scenario => "Legacy payment provider integration";

    public void Run(Action<string> writeLine)
    {
        var provider = new LegacyPaymentProvider();
        IPaymentProcessor payments = new PaymentAdapter(provider);

        writeLine(payments.Pay(12.50m));
        writeLine($"Total charged: {provider.TotalChargedInCents} cents.");
    }
}
