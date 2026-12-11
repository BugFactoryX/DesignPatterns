namespace DesignPatterns.Console.Patterns.Integration.Saga;

public enum SagaStep
{
    CreateOrder,
    ReserveInventory,
    ProcessPayment,
    ConfirmOrder
}
