# State

## Overview

An order moves from pending to paid to shipped. A pending order can instead be cancelled.

## Category

[Behavioral](../README.md)

## Difficulty

**Advanced**. Follow legal transitions and identify which state rejects each invalid action.

## Intent

Delegates order operations to objects that encode the current lifecycle state.

## Problem

Each order operation has different rules depending on the lifecycle state. Repeating state checks in every operation spreads the transition rules.

## Without the Pattern

A guarded setter works for a small lifecycle. Adding operations to the order adds separate branches over the same state list.

```csharp
if (status != OrderStatus.Paid)
{
    throw new InvalidOperationException("Pay for the order before shipping.");
}
status = OrderStatus.Shipped;
```

## Solution

Order delegates actions to its current OrderState. A concrete state returns the next state for operations it supports and inherits rejection for the others. The order changes state only when the operation returns successfully.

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
- [`PaidState`](PaidState.cs) allows shipping.
- [`ShippedState`](ShippedState.cs) is the terminal shipped state.
- [`CancelledState`](CancelledState.cs) is the terminal cancelled state.
- [`StateExample`](StateExample.cs) creates and runs the scenario.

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

## Implementation

Call operations on the order. The current state determines the operation's outcome and next step.

```csharp
var order = new Order();
order.Pay();
order.Ship();
var shipped = order.Status == OrderStatus.Shipped;
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run State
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

## Common Mistakes

Letting callers assign state directly bypasses the valid transition rules.

## Related Patterns

- [Strategy](../../Behavioral/Strategy/README.md) uses delegated objects for caller-selected policies.
- [Memento](../../Behavioral/Memento/README.md) captures state for intentional restoration.

## Summary

Route actions through the current state so lifecycle rules control every transition.
