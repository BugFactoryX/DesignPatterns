namespace DesignPatterns.Console.Patterns.Integration.Saga;

public sealed class CheckoutOrder
{
    private readonly SagaStep? _rejectedStep;
    private readonly SagaCompensation? _rejectedCompensation;

    public CheckoutOrder(SagaStep? rejectedStep = null, SagaCompensation? rejectedCompensation = null)
    {
        if (rejectedStep is { } step && !Enum.IsDefined(step))
        {
            throw new ArgumentOutOfRangeException(nameof(rejectedStep));
        }

        if (rejectedCompensation is { } compensation && !Enum.IsDefined(compensation))
        {
            throw new ArgumentOutOfRangeException(nameof(rejectedCompensation));
        }

        _rejectedStep = rejectedStep;
        _rejectedCompensation = rejectedCompensation;
    }

    public CheckoutStatus Status { get; private set; } = CheckoutStatus.New;

    public bool InventoryReserved { get; private set; }

    public bool PaymentCaptured { get; private set; }

    internal bool TryPerform(SagaStep step)
    {
        if (step == _rejectedStep)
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
        if (action == _rejectedCompensation)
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
