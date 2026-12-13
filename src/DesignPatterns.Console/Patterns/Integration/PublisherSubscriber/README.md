# Publisher-Subscriber

## Pattern Overview

A shipping desk publishes a dispatch event. Warehouse and customer subscribers receive it because they subscribe to the shipment topic.

**Category** [Integration](../README.md)

## Difficulty

🟡 **Intermediate**. Follow an event from its producer through a topic.

## Prerequisites

Be comfortable passing an `Action<T>` callback and using an enum and a record to represent a typed topic and its message. Read Observer first to see how multiple listeners receive a notification, then follow how the broker routes messages by topic. [Observer](../../Behavioral/Observer/README.md) · [Coupling and cohesion](../../../../../docs/LEARNING_GUIDE.md#coupling-and-cohesion)

## Intent

Send events through an intermediary so publishers and subscribers can evolve independently.

## The Problem

Shipping needs to announce dispatches without keeping a list of clients. Inventory notifications need their own audience.

## Real-World Analogy

Subscribe to one news topic and you receive its stories. The author publishes to the topic and can leave the subscriber list to the platform.

## Without the Pattern

Have the shipping desk call the warehouse and customer updater directly. Each new destination then requires another change to shipping.

## With the Pattern

ShippingDesk publishes a TopicMessage to TopicBroker using a MessageTopic. Subscribers register their callbacks with the broker. The broker takes a snapshot of the matching subscriptions and invokes them in order. This example uses synchronous in-memory delivery. Durability, acknowledgment, and failure recovery are responsibilities of a production broker.

```csharp
var broker = new TopicBroker();
broker.Subscribe(MessageTopic.Shipment, message => writeLine(message.Text));
var desk = new ShippingDesk(broker);
desk.Dispatch(101);
```

## UML Class Diagram

```mermaid
classDiagram
    ShippingDesk --> TopicBroker : publishes
    TopicBroker ..> TopicMessage : routes
    TopicMessage --> MessageTopic : identifies topic
    PublisherSubscriberExample ..> TopicBroker : subscribes
    PublisherSubscriberExample ..> ShippingDesk : dispatches
```

## File-by-File Explanation

| File | Responsibility |
| --- | --- |
| [PublisherSubscriberExample.cs](PublisherSubscriberExample.cs) | Registers two shipping listeners and one inventory listener, then publishes on both topics. |
| [ShippingDesk.cs](ShippingDesk.cs) | Owns the dispatch operation and publishes its event without receiver references. |
| [TopicBroker.cs](TopicBroker.cs) | Owns subscriptions and delivers to those matching the message topic. |
| [TopicMessage.cs](TopicMessage.cs) | Carries the event text with its topic. |
| [MessageTopic.cs](MessageTopic.cs) | Names the demonstration's two channels. |

## Step-by-Step Execution

Start with [PublisherSubscriberExample.cs](PublisherSubscriberExample.cs). Subscribe the warehouse and customer update to Shipment. Subscribe the dashboard to Inventory. Dispatch order 101, then publish an inventory update. Watch which listeners see each message.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Publisher-Subscriber
```

## Expected Output

```text
Scenario: Routing shipment and inventory messages
Warehouse: Order 101 was dispatched.
Customer update: Order 101 was dispatched.
Inventory dashboard: Stock for BOOK changed to 12 units.
```

## Unit Tests Explained

Tests verify topic isolation, fan-out, duplicate subscription protection, removal, and the delivery snapshot when a callback adds a subscription. [PublisherSubscriberTests.cs](../../../../../tests/DesignPatterns.Tests/Integration/PublisherSubscriberTests.cs)

## When to Use

Use a broker when several independent consumers may react to events and join or leave without editing a producer.

## When Not to Use

Call the collaborator directly when an operation requires its immediate result and both responsibilities naturally belong together.

## Practical Exercise

Add an audit subscriber to the shipment topic. Verify that ShippingDesk requires no change and that the inventory listener still receives only inventory updates.

## Related Patterns

In [Observer](../../Behavioral/Observer/README.md), receivers subscribe to a subject object. Here the broker owns the topics and subscriptions.

[Back to Integration](../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Learning guide](../../../../../docs/LEARNING_GUIDE.md)
