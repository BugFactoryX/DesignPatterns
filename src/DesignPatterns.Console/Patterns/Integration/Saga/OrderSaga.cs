namespace DesignPatterns.Console.Patterns.Integration.Saga;

public static class OrderSaga
{
    private static readonly SagaStep[] CheckoutSteps =
    [
        SagaStep.CreateOrder,
        SagaStep.ReserveInventory,
        SagaStep.ProcessPayment,
        SagaStep.ConfirmOrder
    ];

    public static SagaResult Execute(CheckoutOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.Status != CheckoutStatus.New)
        {
            throw new InvalidOperationException("The saga requires a new checkout.");
        }

        var completed = new List<SagaStep>();
        foreach (var step in CheckoutSteps)
        {
            if (!order.TryPerform(step))
            {
                return Compensate(order, step, completed);
            }

            completed.Add(step);
        }

        return new SagaResult(null, completed.AsReadOnly(), []);
    }

    private static SagaResult Compensate(CheckoutOrder order, SagaStep failedStep, List<SagaStep> completed)
    {
        var attempts = new List<CompensationAttempt>();
        for (var index = completed.Count - 1; index >= 0; index--)
        {
            var action = completed[index] switch
            {
                SagaStep.CreateOrder => SagaCompensation.CancelOrder,
                SagaStep.ReserveInventory => SagaCompensation.ReleaseInventory,
                SagaStep.ProcessPayment => SagaCompensation.RefundPayment,
                _ => throw new InvalidOperationException("Only work before confirmation can be compensated here.")
            };
            attempts.Add(new CompensationAttempt(action, order.TryCompensate(action)));
        }

        return new SagaResult(failedStep, completed.AsReadOnly(), attempts.AsReadOnly());
    }
}
