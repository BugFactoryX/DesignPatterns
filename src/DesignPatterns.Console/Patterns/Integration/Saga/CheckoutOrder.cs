namespace DesignPatterns.Console.Patterns.Integration.Saga;

public sealed class CheckoutOrder(SagaStep? rejectedStep = null, SagaCompensation? rejectedCompensation = null)
{
    public CheckoutStatus Status { get; private set; } = CheckoutStatus.New;

    public bool InventoryReserved { get; private set; }

    public bool PaymentCaptured { get; private set; }

    internal bool TryPerform(SagaStep step)
    {
        if (step == rejectedStep)
        {
            return false;
        }

        switch (step)
        {
            case SagaStep.CreateOrder:
                Status = CheckoutStatus.Created;
                break;
            case SagaStep.ReserveInventory:
                InventoryReserved = true;
                break;
            case SagaStep.ProcessPayment:
                PaymentCaptured = true;
                break;
            case SagaStep.ConfirmOrder:
                Status = CheckoutStatus.Confirmed;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(step));
        }

        return true;
    }

    internal bool TryCompensate(SagaCompensation action)
    {
        if (action == rejectedCompensation)
        {
            return false;
        }

        switch (action)
        {
            case SagaCompensation.RefundPayment:
                PaymentCaptured = false;
                break;
            case SagaCompensation.ReleaseInventory:
                InventoryReserved = false;
                break;
            case SagaCompensation.CancelOrder:
                Status = CheckoutStatus.Cancelled;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(action));
        }

        return true;
    }
}
