namespace DesignPatterns.Tests.Integration;

public sealed class SagaTests
{
    [Fact]
    public void SuccessfulCheckoutCompletesAllStepsInOrder()
    {
        var order = new CheckoutOrder();

        var result = OrderSaga.Execute(order);

        Assert.Null(result.FailedStep);
        Assert.Equal([SagaStep.CreateOrder, SagaStep.ReserveInventory, SagaStep.ProcessPayment, SagaStep.ConfirmOrder],
            result.CompletedSteps);
        Assert.Empty(result.Compensations);
        Assert.False(result.NeedsAttention);
        Assert.Equal(CheckoutStatus.Confirmed, order.Status);
        Assert.True(order.InventoryReserved);
        Assert.True(order.PaymentCaptured);
    }

    [Fact]
    public void AFailedFirstStepLeavesNoWorkToCompensate()
    {
        var order = new CheckoutOrder(SagaStep.CreateOrder);

        var result = OrderSaga.Execute(order);

        Assert.Equal(SagaStep.CreateOrder, result.FailedStep);
        Assert.Empty(result.CompletedSteps);
        Assert.Empty(result.Compensations);
        Assert.Equal(CheckoutStatus.New, order.Status);
        Assert.False(order.InventoryReserved);
        Assert.False(order.PaymentCaptured);
    }

    [Fact]
    public void RejectedPaymentCompensatesOnlyWorkThatCompleted()
    {
        var order = new CheckoutOrder(SagaStep.ProcessPayment);

        var result = OrderSaga.Execute(order);

        Assert.Equal(SagaStep.ProcessPayment, result.FailedStep);
        Assert.Equal([SagaStep.CreateOrder, SagaStep.ReserveInventory], result.CompletedSteps);
        Assert.Equal([SagaCompensation.ReleaseInventory, SagaCompensation.CancelOrder],
            result.Compensations.Select(attempt => attempt.Action));
        Assert.All(result.Compensations, attempt => Assert.True(attempt.Succeeded));
        Assert.Equal(CheckoutStatus.Cancelled, order.Status);
        Assert.False(order.InventoryReserved);
        Assert.False(order.PaymentCaptured);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(SagaCompensation.RefundPayment, true)]
    public void RejectedConfirmationCompensatesInReverseOrderAndReportsUnrefundedPayment(
        SagaCompensation? rejectedCompensation, bool paymentRemains)
    {
        var order = new CheckoutOrder(SagaStep.ConfirmOrder, rejectedCompensation);

        var result = OrderSaga.Execute(order);

        Assert.Equal(SagaStep.ConfirmOrder, result.FailedStep);
        Assert.Equal([SagaStep.CreateOrder, SagaStep.ReserveInventory, SagaStep.ProcessPayment], result.CompletedSteps);
        Assert.Equal(
            [
                new CompensationAttempt(SagaCompensation.RefundPayment, !paymentRemains),
                new CompensationAttempt(SagaCompensation.ReleaseInventory, true),
                new CompensationAttempt(SagaCompensation.CancelOrder, true)
            ],
            result.Compensations);
        Assert.Equal(paymentRemains, result.NeedsAttention);
        Assert.Equal(CheckoutStatus.Cancelled, order.Status);
        Assert.False(order.InventoryReserved);
        Assert.Equal(paymentRemains, order.PaymentCaptured);
    }

    [Fact]
    public void CompletedCheckoutCannotBeRunAgainInTheSameState()
    {
        var order = new CheckoutOrder();
        var completed = OrderSaga.Execute(order);
        Assert.Null(completed.FailedStep);

        Assert.Throws<InvalidOperationException>(() => OrderSaga.Execute(order));

        Assert.Equal(CheckoutStatus.Confirmed, order.Status);
        Assert.True(order.PaymentCaptured);
    }

    [Fact]
    public void CheckoutRejectsAnUndefinedScriptedStepOrCompensation()
    {
        const SagaStep undefinedStep = (SagaStep)99;
        const SagaCompensation undefinedCompensation = (SagaCompensation)99;

        var stepFailure = Assert.Throws<ArgumentOutOfRangeException>(() => new CheckoutOrder(undefinedStep));
        var compensationFailure = Assert.Throws<ArgumentOutOfRangeException>(
            () => new CheckoutOrder(rejectedCompensation: undefinedCompensation));

        Assert.Equal("rejectedStep", stepFailure.ParamName);
        Assert.Equal("rejectedCompensation", compensationFailure.ParamName);
    }
}
