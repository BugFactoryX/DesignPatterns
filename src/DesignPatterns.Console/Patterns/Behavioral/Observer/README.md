# Observer

## Overview

Two displays receive a stock price update. One leaves the subscription before the next change.

## Category

[Behavioral](../README.md)

## Difficulty

**Intermediate**. Follow registration, notification, and removal from the subscriber list.

## Intent

Notifies subscribed displays when a stock price changes.

## Problem

A stock model should be able to publish changes to a changing set of clients without importing their concrete types.

## Without the Pattern

A fixed set of callbacks can be called directly. Each new display then changes the code that updates the stock.

```csharp
var update = new StockPriceChange("ACME", 100m, 105m);
desk.PriceChanged(update);
audit.PriceChanged(update);
```

## Solution

Stock updates its price immediately and queues a notification with the subscribers present when it accepts the change. It delivers each notification to those subscribers in subscription order before delivering later changes. A callback can change the price again and its notification joins the same queue. Subscribe and unsubscribe affect price changes accepted afterward.

The outermost `SetPrice` call dispatches the queue synchronously. If a callback throws, dispatch continues to other recipients and queued notifications. After delivery, that outer call reports the collected failures in an `AggregateException`. The price reflects the latest accepted change, and subsequent updates can still be dispatched.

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
- [`StockPriceChange`](StockPriceChange.cs) contains the previous price, current price, and symbol.
- [`ObserverExample`](ObserverExample.cs) creates and runs the scenario.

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

## Implementation

Register displays for the period they need updates. After an unsubscribe, the next change is delivered to the remaining subscribers.

```csharp
var display = new PriceDisplay();
stock.Subscribe(display);
stock.SetPrice(105m);
stock.Unsubscribe(display);
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Observer
```

## Expected Output

```text
Scenario: Stock price notifications
Desk display: ACME 100.00 -> 105.00
Desk display: ACME 105.00 -> 107.50
Audit display: ACME 100.00 -> 105.00
```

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

## Common Mistakes

Leaving a subscription active after its consumer is done can keep the consumer alive and cause unwanted callbacks.

## Related Patterns

- [Mediator](../../Behavioral/Mediator/README.md) coordinates interaction between peers using routing rules.
- [State](../../Behavioral/State/README.md) changes what operations an object allows as its lifecycle evolves.

## Summary

Publish changes through a subscriber contract and manage subscription lifetime explicitly.
