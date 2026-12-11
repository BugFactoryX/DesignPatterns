namespace DesignPatterns.Console.Patterns.Integration.Saga;

public sealed class SagaExample : ISynchronousPatternExample
{
    public string Name => "Saga";

    public string Description => "Coordinates checkout steps and compensates completed work in reverse order.";

    public string Scenario => "Completing or compensating an order checkout";

    public PatternCategory Category => PatternCategory.Integration;

    public void Run(Action<string> writeLine)
    {
        ShowCheckout("Successful checkout", new CheckoutOrder(), writeLine);
        ShowCheckout("Confirmation failed", new CheckoutOrder(rejectedStep: SagaStep.ConfirmOrder), writeLine);
        ShowCheckout("Confirmation and refund failed",
            new CheckoutOrder(SagaStep.ConfirmOrder, SagaCompensation.RefundPayment), writeLine);
    }

    private static void ShowCheckout(string scenario, CheckoutOrder order, Action<string> writeLine)
    {
        writeLine(scenario);
        var result = OrderSaga.Execute(order);
        writeLine($"Completed steps: {string.Join(", ", result.CompletedSteps)}");
        if (result.FailedStep is { } failedStep)
        {
            writeLine($"Failed step: {failedStep}");
        }

        foreach (var attempt in result.Compensations)
        {
            var status = attempt.Succeeded ? "succeeded" : "failed";
            writeLine($"{attempt.Action}: {status}");
        }

        writeLine($"Final state: {order.Status}, inventory reserved: {order.InventoryReserved}, payment captured: {order.PaymentCaptured}.");
        if (result.NeedsAttention)
        {
            writeLine("Checkout needs attention because compensation failed.");
        }
    }
}
