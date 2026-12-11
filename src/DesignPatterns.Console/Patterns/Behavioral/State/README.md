# State

## Pattern Overview

An order moves from pending to paid to shipped. A pending order can instead be cancelled.

**Category** [Behavioral](../README.md)

## Difficulty

🔴 **Advanced**. Follow legal transitions and identify which state rejects each invalid action.

## Prerequisites

Understand delegation through a shared object contract. Read Strategy first, then notice who chooses each behavior object in this example. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Delegates order operations to objects that encode the current lifecycle state.

## The Problem

Each order operation has different rules depending on the lifecycle state. Repeating state checks in every operation spreads the transition rules.

## Real-World Analogy

A parcel can be waiting for payment, paid, or already shipped. The action available at the counter depends on the parcel's current stage, and some actions move it to the next stage.

## Without the Pattern

A guarded setter works for a small lifecycle.

```csharp
if (status != OrderStatus.Paid)
{
    throw new InvalidOperationException("Pay for the order before shipping.");
}
status = OrderStatus.Shipped;
```

## Why the Previous Solution Becomes a Problem

A guarded setter is fine for a few statuses. Adding payment, shipping, and cancellation can scatter the same status decisions across multiple methods. One branch may allow an action that another branch assumes is forbidden.

## With the Pattern

`Order` delegates each request to its current `OrderState` and replaces that object with the returned state. Concrete states own the actions available in that stage.

```csharp
var order = new Order();
order.Pay();
order.Ship();
var shipped = order.Status == OrderStatus.Shipped;
```

[Full runnable example](StateExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class Order {
        +Pay()
        +Ship()
        +Cancel()
    }
    class OrderState {
        <<abstract>>
        +Pay() OrderState
        +Ship() OrderState
        +Cancel() OrderState
    }
    Order *-- OrderState : current state
    OrderState <|-- PendingState
    OrderState <|-- PaidState
    OrderState <|-- ShippedState
    OrderState <|-- CancelledState
    PendingState ..> PaidState : pay
    PendingState ..> CancelledState : cancel
    PaidState ..> ShippedState : ship
```

## Pattern Participants

- [`Order`](Order.cs) is the context. It replaces its state after each legal action.
- [`OrderState`](OrderState.cs) defines the action contract and default rejection.
- [`PendingState`](PendingState.cs) allows paying or cancelling.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
State/
├── OrderStatus.cs
├── OrderState.cs
├── PendingState.cs
├── PaidState.cs
├── ShippedState.cs
├── CancelledState.cs
├── Order.cs
├── StateExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`OrderStatus.cs`](OrderStatus.cs) | State label | Names the four status values that callers can observe. | Distinguishes displayable status from the behavior object. |
| [`OrderState.cs`](OrderState.cs) | State contract | Declares actions and supplies the default rejections. | Lets each concrete state override only its permitted transitions. |
| [`PendingState.cs`](PendingState.cs) | Concrete state | Allows payment or cancellation and returns the next state. | Defines the actions available before payment. |
| [`PaidState.cs`](PaidState.cs) | Concrete state | Allows shipping and returns a shipped state. | Defines the next step after payment. |
| [`ShippedState.cs`](ShippedState.cs) | Terminal state | Reports the shipped status and inherits default action rejections. | Prevents reopening the completed shipping workflow. |
| [`CancelledState.cs`](CancelledState.cs) | Terminal state | Reports the cancelled status and inherits default action rejections. | Prevents later payment or shipment for a cancelled order. |
| [`Order.cs`](Order.cs) | Context | Stores the current state and replaces it after allowed actions. | Gives callers stable operations while their behavior changes with state. |
| [`StateExample.cs`](StateExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`OrderStatus.cs`](OrderStatus.cs) and [`OrderState.cs`](OrderState.cs), then read the remaining roles in table order. Read [`StateExample.cs`](StateExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run State
```

1. The runner creates an `Order` in `PendingState`. `Pay()` delegates to that state, which returns `PaidState`.
2. `Ship()` delegates to the paid state and moves the order to `ShippedState`. A later call to `Cancel()` raises the default rejection, which the runner prints.
3. A second fresh order calls `Cancel()` while pending and reaches `CancelledState`. The difference comes from the current state, although the action is the same.

These are the permitted state transitions. Each unfinished order begins in Pending.

```mermaid
stateDiagram-v2
    [*] --> Pending
    Pending --> Paid: Pay()
    Pending --> Cancelled: Cancel()
    Paid --> Shipped: Ship()
```

## Expected Output

```text
Scenario: Order lifecycle
Order: Pending
Order: Paid
Order: Shipped
Cannot cancel an order in the Shipped state.
Second order: Cancelled
```

## Unit Tests Explained

[Open StateTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/StateTests.cs) to see what the example guarantees.

- `PayingThenShippingTransitionsTheOrder` checks the normal path through pending, paid, and shipped.
- `ShippingBeforePaymentLeavesTheOrderPending` checks both the rejection and the unchanged order state.
- `CancellingAPendingOrderPreventsLaterPayment` and `ShippedOrderRejectsCancellation` cover the terminal states.

## When to Use

Use State when an object's lifecycle changes the meaning or availability of several operations.

## When Not to Use

Keep one guarded transition table for a tiny workflow that only changes labels.

## Advantages

Rules for one phase are grouped in one concrete type and invalid actions keep the existing state.

## Disadvantages

Each state adds a class. Reading the full lifecycle requires looking across states or using a transition diagram.

## Real-World Use Cases

Order handling, document review, and player or connection lifecycles.

## Common Beginner Mistakes

Letting callers assign state directly bypasses the valid transition rules.

## Practical Exercise

Make a small table with Pending, Paid, Shipped, and Cancelled as rows and Pay, Ship, and Cancel as columns. Predict each state or rejection and check your table against the four state classes.

## Related Patterns

- [Strategy](../../Behavioral/Strategy/README.md) uses delegated objects for caller-selected policies.
- [Memento](../../Behavioral/Memento/README.md) captures state for intentional restoration.

## Summary

Route actions through the current state so lifecycle rules control every transition.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Mediator](../Mediator/README.md) | [Memento](../Memento/README.md) |
