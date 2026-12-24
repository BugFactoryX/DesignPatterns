# Observer

## Pattern Overview

Two displays receive a stock price update. One leaves the subscription before the next change.

**Category** [Behavioral](../README.md)

## Difficulty

🟡 **Intermediate**. Follow registration, notification, and removal from the subscriber list.

## Prerequisites

Know how an object calls an interface method on several recipients. A queue helps keep events in the order they were accepted. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Notifies subscribed displays when a stock price changes.

## The Problem

A stock model should be able to publish changes to a changing set of clients without importing their concrete types.

## Real-World Analogy

When you subscribe to a shop's price alerts, the shop can notify everyone on its current mailing list. Leaving the list changes who receives later alerts.

## Without the Pattern

A fixed set of callbacks can be called directly.

```csharp
var update = new StockPriceChange("ACME", 100m, 105m);
desk.PriceChanged(update);
audit.PriceChanged(update);
```

## Why the Previous Solution Becomes a Problem

Calling two displays directly works for a fixed pair. A list of hard-coded receivers has to be changed whenever a new display joins or leaves, and delivery order becomes important if a callback itself changes the price.

## With the Pattern

`Stock` owns subscriptions and synchronously dispatches accepted price changes in FIFO order. Each queued notification owns its recipient snapshot. Reentrant calls queue later changes, and callback failures are collected and reported after delivery. Each accepted change updates `Price` immediately. The outermost `SetPrice()` reports collected callback failures as an `AggregateException` after the queue has drained.

This example supports reentrant updates on one caller thread. Concurrent producers need their own synchronization and dispatch policy.

```csharp
var stock = new Stock("ACME", 100m);
var display = new PriceDisplay();
stock.Subscribe(display);
stock.SetPrice(105m);
stock.Unsubscribe(display);
```

[Full runnable example](ObserverExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class Stock {
        +Subscribe(IStockObserver observer)
        +Unsubscribe(IStockObserver observer)
        +SetPrice(decimal price)
    }
    class IStockObserver {
        <<interface>>
        +PriceChanged(StockPriceChange change)
    }
    class StockPriceChange {
        +decimal Previous
        +decimal Current
    }
    class Notification
    Stock o-- "0..*" IStockObserver : subscribers
    Stock *-- "0..*" Notification : queues
    Notification --> StockPriceChange : change
    Notification o-- "0..*" IStockObserver : recipients
    IStockObserver <|.. PriceDisplay
    PriceDisplay o-- StockPriceChange : records
```

## Pattern Participants

- [`Stock`](Stock.cs) is the subject. It manages subscriptions and publishes changes.
- [`IStockObserver`](IStockObserver.cs) defines the callback contract.
- [`PriceDisplay`](PriceDisplay.cs) collects the notifications it receives.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Observer/
├── IStockObserver.cs
├── StockPriceChange.cs
├── PriceDisplay.cs
├── Stock.cs
├── ObserverExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`StockPriceChange.cs`](StockPriceChange.cs) | Notification data | Stores symbol, previous price, and current price. | Gives every recipient the same transition data. |
| [`IStockObserver.cs`](IStockObserver.cs) | Observer contract | Declares `PriceChanged()` for subscribers. | Keeps the stock independent of concrete displays. |
| [`Stock.cs`](Stock.cs) | Subject | Owns subscriptions and drains queued changes and their recipient snapshots. | Keeps subscription and delivery order rules in the producer. |
| [`PriceDisplay.cs`](PriceDisplay.cs) | Concrete observer | Records the updates it receives through the callback. | Provides an observable result for the console example and tests. |
| [`ObserverExample.cs`](ObserverExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`StockPriceChange.cs`](StockPriceChange.cs) and [`IStockObserver.cs`](IStockObserver.cs), then read the remaining roles in table order. Read [`ObserverExample.cs`](ObserverExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Observer
```

1. The runner creates ACME at €100 and subscribes the desk and audit displays.
2. `SetPrice(105m)` records a change and notifies both subscribed displays through `PriceChanged()`. The runner then unsubscribes audit.
3. The next call, `SetPrice(107.50m)`, reaches only the desk. The runner prints the two separate update lists so the subscription difference is visible.

Removing the audit display changes the recipient list for the following price update.

```mermaid
sequenceDiagram
    participant Example as ObserverExample
    participant Stock
    participant Desk as PriceDisplay (desk)
    participant Audit as PriceDisplay (audit)
    Note over Stock,Audit: Both displays are subscribed
    Example->>Stock: SetPrice(105m)
    Stock->>Desk: PriceChanged(change)
    Stock->>Audit: PriceChanged(change)
    Example->>Stock: Unsubscribe(audit)
    Example->>Stock: SetPrice(107.50m)
    Stock->>Desk: PriceChanged(change)
```

## Expected Output

```text
Scenario: Stock price notifications
Desk display: ACME 100.00 -> 105.00
Desk display: ACME 105.00 -> 107.50
Audit display: ACME 100.00 -> 105.00
```

## Unit Tests Explained

[Open ObserverTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/ObserverTests.cs) to see what the example guarantees.

- `BothDisplaysReceiveChangesUntilOneUnsubscribes` and `DuplicateSubscriptionsAndUnchangedPricesProduceNoExtraUpdates` demonstrate normal subscription and delivery rules.
- `ReentrantChangesReachBothObserversOnceInTheOrderTheyWereAccepted` checks FIFO order and single delivery during callback-triggered changes.
- `SubscriptionChangesOnlyAffectPriceChangesAcceptedAfterThem` checks when recipients are recorded. `CallbackFailuresAreReportedAfterDeliveryAndTheNextChangeStillWorks` checks that delivery continues and a later update still works.

## When to Use

Use Observer when one subject publishes changes to a dynamic set of interested objects.

## When Not to Use

Use a direct method call for a single fixed recipient with a stable relationship.

## Advantages

Subscribers can join or leave without changing the stock model's knowledge of display types.

## Disadvantages

Subjects retain subscriber references until removal and keep queued recipients until delivery. A slow synchronous callback delays subsequent notifications.

## Real-World Use Cases

UI change notifications, in-process event subscriptions, and live metrics displays.

## Common Beginner Mistakes

Leaving a subscription active after its consumer is done can keep the consumer alive and cause unwanted callbacks.

## Practical Exercise

Predict the output if audit unsubscribes before the first change instead. For a second case, draw the recipient lists when one callback changes the price during notification.

## Related Patterns

- [Mediator](../../Behavioral/Mediator/README.md) coordinates interaction between peers using routing rules.
- [State](../../Behavioral/State/README.md) changes what operations an object allows as its lifecycle evolves.

## Summary

Publish changes through a subscriber contract and manage subscription lifetime explicitly.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Chain of Responsibility](../ChainOfResponsibility/README.md) | [Mediator](../Mediator/README.md) |
