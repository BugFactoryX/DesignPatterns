# Saga

## Pattern Overview

Checkout creates an order, reserves inventory, takes payment, and confirms the order. If confirmation fails, earlier actions may already have taken effect. A Saga coordinates the actions that address that partial outcome.

**Category** [Integration](../README.md)

## Difficulty

🔴 **Advanced**. Track how a failed checkout step changes the sequence of business actions.

## Prerequisites

Know how enums identify steps, how records carry results, and how a list preserves execution order. Review Unit of Work for rollback, then follow how compensating actions undo completed checkout steps in reverse order and how the saga reports a failed compensation. [Unit of Work](../../Application/UnitOfWork/README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order)

## Intent

Coordinate independently committed business steps and define the compensating work that a later failure triggers.

## The Problem

If payment succeeds and confirmation fails, returning an error to checkout does nothing about the captured payment or reserved stock. A partial failure needs an explicit outcome.

## Real-World Analogy

Planning a trip can involve booking a flight, a hotel and transport separately. If the last booking fails, the earlier bookings each have their own cancellation or refund process.

## Without the Pattern

Call order creation, inventory, payment, and confirmation in sequence. A try/catch can report the failed call. It still needs to know which earlier steps completed and which business operation can compensate each one.

```csharp
createOrder();
reserveInventory();
processPayment();
confirmOrder();
```

## With the Pattern

`OrderSaga` runs the checkout steps in order and records each completed step. When a step is rejected, it visits the completed list in reverse and attempts its compensations. A failed compensation is recorded so recovery can be considered separately. The runner prints both the attempt outcomes and the actual order, inventory, and payment state.

The checkout's optional scripted failures must identify a defined forward step or compensation. Invalid simulation inputs are rejected when the checkout is constructed.

```csharp
var order = new CheckoutOrder(SagaStep.ConfirmOrder, SagaCompensation.RefundPayment);
var result = OrderSaga.Execute(order);
writeLine($"Needs attention: {result.NeedsAttention}");
writeLine($"Payment captured: {order.PaymentCaptured}");
```

Both values are true in this case. Inventory release and cancellation can succeed while the refund still needs attention.

[Full runnable example](SagaExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    SagaExample ..> OrderSaga : executes checkout
    SagaExample ..> CheckoutOrder : reads actual state
    OrderSaga ..> CheckoutOrder : performs and compensates
    OrderSaga ..> SagaStep : chooses forward steps
    OrderSaga ..> SagaCompensation : chooses recovery actions
    OrderSaga ..> SagaResult : returns
    CheckoutOrder --> CheckoutStatus : holds state
    SagaResult --> CompensationAttempt : records outcomes
    CompensationAttempt --> SagaCompensation : identifies action
```

## Sequence Diagram

```mermaid
sequenceDiagram
    participant App as Checkout example
    participant Saga as Order saga
    participant State as Checkout order
    App->>Saga: Execute
    Saga->>State: Create order
    Saga->>State: Reserve inventory
    Saga->>State: Process payment
    Saga->>State: Confirm order
    State-->>Saga: Rejected
    Saga->>State: Refund payment
    State-->>Saga: Refund failed
    Saga->>State: Release inventory
    State-->>Saga: Released
    Saga->>State: Cancel order
    State-->>Saga: Cancelled
    Saga-->>App: Compensation outcomes and needs attention
    Note over App,State: Order cancelled and payment still captured
```

## File-by-File Explanation

The `Saga` folder contains the runner and its participating types. Start with [OrderSaga.cs](OrderSaga.cs) and follow the forward steps and reverse compensations before inspecting CheckoutOrder's resulting state.

| File | Role and responsibility |
| --- | --- |
| [SagaExample.cs](SagaExample.cs) | Runs success, failed confirmation, and failed refund. Prints the observed state after each run. |
| [OrderSaga.cs](OrderSaga.cs) | Owns the fixed checkout sequence and compensates completed steps in reverse. |
| [CheckoutOrder.cs](CheckoutOrder.cs) | Simulates local order, stock, and payment operations with optional rejections. |
| [CheckoutStatus.cs](CheckoutStatus.cs) | Names the visible order lifecycle states. |
| [SagaStep.cs](SagaStep.cs) | Names the four forward checkout operations. |
| [SagaCompensation.cs](SagaCompensation.cs) | Names the three checkout recovery actions. |
| [SagaResult.cs](SagaResult.cs) | Records the failed step, completed steps, and compensation outcomes. |
| [CompensationAttempt.cs](CompensationAttempt.cs) | Pairs each compensation with its success result. |

## Step-by-Step Execution

1. Complete creation, reservation, payment, and confirmation. Inventory is reserved and payment is captured for the confirmed order.
2. Reject confirmation on another order. Refund payment, release inventory, and cancel the order in reverse order.
3. Reject the refund as well. Continue with the remaining compensations and examine the actual state. The order is cancelled and inventory is free, while payment is still captured.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Saga
```

## Expected Output

```text
Scenario: Completing or compensating an order checkout
Successful checkout
Completed steps: CreateOrder, ReserveInventory, ProcessPayment, ConfirmOrder
Final state: Confirmed, inventory reserved: True, payment captured: True.
Confirmation failed
Completed steps: CreateOrder, ReserveInventory, ProcessPayment
Failed step: ConfirmOrder
RefundPayment: succeeded
ReleaseInventory: succeeded
CancelOrder: succeeded
Final state: Cancelled, inventory reserved: False, payment captured: False.
Confirmation and refund failed
Completed steps: CreateOrder, ReserveInventory, ProcessPayment
Failed step: ConfirmOrder
RefundPayment: failed
ReleaseInventory: succeeded
CancelOrder: succeeded
Final state: Cancelled, inventory reserved: False, payment captured: True.
Checkout needs attention because compensation failed.
```

## Unit Tests Explained

The tests assert the four successful steps, an early failure with no compensations, payment rejection with only completed work compensated, reverse order after confirmation fails, and the observed state after a failed refund. They also verify that a completed checkout cannot be started again on the same state and that undefined scripted steps or compensations are rejected. [SagaTests.cs](../../../../../tests/DesignPatterns.Tests/Integration/SagaTests.cs)

## Advantages and Disadvantages

| Advantage | Trade-off |
| --- | --- |
| Each participant can own its local transaction. | Other readers may observe intermediate states before the workflow reaches its outcome. |
| The orchestrator makes the intended order and recovery decisions visible. | Each completed step needs a business-specific recovery policy. Compensations can fail and may need retry or human recovery. |

## When to Use

Use a Saga for a business process spanning independently committed steps when the domain accepts intermediate states and defines compensation.

## When Not to Use

Use a transaction for changes governed by one transactional boundary when they need to commit together. For work with irreversible effects, design the workflow around an explicit point of no return and a recovery policy.

## Simulation and Production

A database rollback discards uncommitted changes inside one transaction. A Saga compensation such as a refund creates a new business change after the original payment has committed. Independent steps can be visible to others before recovery. Eventual consistency means the workflow can converge on a resolved state as compensations and retries finish. A case that needs attention remains unresolved until it is reconciled.

This lesson uses orchestration. One object owns the sequence and calls each participant operation. In choreography, participants react to events and publish the next outcomes. The demo keeps the whole checkout in memory. A real distributed implementation needs durable progress, correlation IDs, idempotent steps and compensations, resumption after a restart, and a way to reconcile uncertain outcomes. [Azure Architecture Center Saga pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/saga)

## Real-World Use Cases

Multi-service checkout, booking several travel services, and workflows that reserve resources and later confirm or release them.

## Common Beginner Mistakes

Running every compensation after a failure can reverse work that never completed. Record completed steps and report unsuccessful recovery actions separately.

## Practical Exercise

Configure rejection at ProcessPayment and predict which compensations run. Then configure rejection of ReleaseInventory during that path and inspect the stock and payment flags.

## Related Patterns

[Unit of Work](../../Application/UnitOfWork/README.md) groups a local transaction. [Transactional Outbox](../TransactionalOutbox/README.md) can carry events between independently owned services. Compare [Saga and Unit of Work](../../../../../docs/PATTERN_COMPARISON.md#saga-vs-unit-of-work).

## Summary

Base compensation on the steps that actually committed, attempt recovery in reverse order and retain unresolved outcomes for reconciliation.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Integration](../README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Transactional Inbox](../TransactionalInbox/README.md) | [Review the pattern comparisons](../../../../../docs/PATTERN_COMPARISON.md) |
