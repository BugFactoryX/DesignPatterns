# Transactional Outbox

## Pattern Overview

The order service needs to tell a warehouse that an order was placed. Save the order and a record of the outgoing event together, then let a relay deliver the event.

**Category** [Integration](../README.md)

## Difficulty

🔴 **Advanced**. Follow two commits and the failure window between publication and its marker.

## Prerequisites

Know how records and collections let the store stage a new state before assigning it. Read Unit of Work first for the commit boundary, then trace how the order and its outgoing message are committed together and why retrying delivery keeps the same message ID. [Unit of Work](../../Application/UnitOfWork/README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order)

## Intent

Store a business change and its outgoing message in one local transaction so a relay can try publication independently.

## The Problem

After checkout saves an order, the warehouse needs its event. If the service stops after saving the order but before sending the event, the warehouse never learns about the order.

## Real-World Analogy

An office records an order and its dispatch instruction in the same ledger. A courier can collect recorded instructions later even if the courier was absent when the order was accepted.

## Without the Pattern

Save the order and then call the broker from the same request. The two calls can succeed or fail independently. Sending first can give the warehouse an event for an order that fails to save.

```csharp
saveOrder(order);
publish(orderPlaced);
```

## With the Pattern

`OrderOutboxStore.SaveOrder` builds a new snapshot that contains both an order and a pending `OrderPlaced` record with a stable message ID. A failure before commit keeps the previous snapshot. `OutboxRelay` later reads pending messages, invokes the publisher, and records the published marker only after the publisher returns.

The optional `beforeCommit` callback runs before either snapshot is applied and can simulate a write failure. A nested order save or publication marker on the same store throws `InvalidOperationException` before applying its snapshot. If the callback throws, the store keeps the previous snapshot so the operation can be retried.

```csharp
var store = new OrderOutboxStore();
store.SaveOrder(new OutboxOrder(101, "Budapest"), messageId: 9001);
var relay = new OutboxRelay(store, message => writeLine($"Published {message.MessageId}"));
relay.PublishPending();
```

[Full runnable example](TransactionalOutboxExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    TransactionalOutboxExample ..> OrderOutboxStore : saves an order
    TransactionalOutboxExample ..> OutboxRelay : runs the relay
    OutboxRelay --> OrderOutboxStore : reads pending messages and marks them
    OrderOutboxStore --> OrderPlaced : records the outgoing event
    OrderOutboxStore --> OutboxOrder : stores the order
```

## Sequence Diagram

```mermaid
sequenceDiagram
    participant App as Order example
    participant Store as In-memory store
    participant Relay as Outbox relay
    participant Broker as Simulated publisher
    App->>Store: Commit order 101 and pending event 9001
    Relay->>Store: Read pending events
    Relay->>Broker: Publish event 9001
    Broker-->>Relay: Accepted
    Relay->>Store: Mark event 9001 published
    Store-->>Relay: Commit fails
    Note over Store,Relay: Event 9001 is still pending
    Relay->>Store: Read pending events on retry
    Relay->>Broker: Publish event 9001 again
    Broker-->>Relay: Accepted
    Relay->>Store: Commit published marker
```

## File-by-File Explanation

The `TransactionalOutbox` folder contains the runner and its participating types. Start with [OrderOutboxStore.cs](OrderOutboxStore.cs) and trace the shared snapshot before following the relay's publication marker.

| File | Role and responsibility |
| --- | --- |
| [TransactionalOutboxExample.cs](TransactionalOutboxExample.cs) | Demonstrates order save failure, a publisher failure, and a failed marker commit after publication. |
| [OutboxOrder.cs](OutboxOrder.cs) | Holds the order number and delivery destination. |
| [OrderPlaced.cs](OrderPlaced.cs) | Represents the outgoing event with its stable message ID and order data. |
| [OrderOutboxStore.cs](OrderOutboxStore.cs) | Commits orders and outbox records together in one in-memory snapshot. |
| [OutboxRelay.cs](OutboxRelay.cs) | Publishes pending events and records each publication after acknowledgement. |

## Step-by-Step Execution

1. Fail the first save and observe that both the orders and pending events stay empty.
2. Repeat the save to commit order 101 and event 9001 together.
3. Try publication while the simulated broker is unavailable. Event 9001 stays pending.
4. Publish again with the broker available but fail the published marker commit.
5. Run the relay again. The broker accepts a second copy with ID 9001, then the store records its published marker.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run "Transactional Outbox"
```

## Expected Output

```text
Scenario: Saving an order and publishing its event
First save: Storage commit failed. Orders 0, pending 0.
Saved order 101 with pending event 9001.
Relay interrupted: Simulated broker unavailable. Pending 1.
Simulated broker accepted event 9001 for order 101.
Relay interrupted: Storage commit failed. Pending 1.
Simulated broker accepted event 9001 for order 101.
Pending after retry: 0. Broker accepted 2 copies.
```

## Unit Tests Explained

The tests simulate failures before either record commits, a publisher failure, and an interruption after broker acceptance. They verify retry with a stable ID, prevent reuse of that ID after publication, and reject an invalid ID. Callback tests verify that rejected nested saves and markers leave the previous orders and pending events intact for retry. [TransactionalOutboxTests.cs](../../../../../tests/DesignPatterns.Tests/Integration/TransactionalOutboxTests.cs)

## Advantages and Disadvantages

| Advantage | Trade-off |
| --- | --- |
| The event follows the same commit as the order, allowing later publication. | A relay adds its own retries, acknowledgement handling, and operational work. |
| A publisher outage leaves committed work available for retry. | The save-after-send gap can deliver multiple copies. A consumer must recognize duplicates. |

## When to Use

Use an outbox when another component needs events for committed business changes even if the publisher is temporarily unavailable.

## When Not to Use

Keep related changes in one local transaction if one database owns both results and no event leaves that boundary. An outbox adds delivery work that would have no consumer.

## Simulation and Production

This single-threaded snapshot illustrates atomic visibility inside one process. Process exit loses both orders and events. A production outbox requires durable transactional storage and a relay that can recover after a restart. Multiple relay workers also need rules for claiming and ordering work. The marker gap permits delivery of the same ID more than once, so consumers need idempotent handling. [Transactional Outbox pattern](https://microservices.io/patterns/data/transactional-outbox.html)

## Real-World Use Cases

Order-created notifications, shipping events from committed orders, and reliable handoff of changes to independently owned services.

## Common Beginner Mistakes

Marking a message published before the publisher acknowledges it can lose delivery. Save the marker after acknowledgment and keep the message ID stable for retries.

## Practical Exercise

Save a second order before running the relay. Let the first event publish and mark successfully, then fail publication of the second. Predict which message IDs the next relay run will see.

## Related Patterns

[Transactional Inbox](../TransactionalInbox/README.md) handles repeated delivery on the consumer side. [Unit of Work](../../Application/UnitOfWork/README.md) groups changes in one local commit. Compare [Outbox and Inbox](../../../../../docs/PATTERN_COMPARISON.md#transactional-outbox-vs-transactional-inbox).

## Summary

Commit the outgoing event with its business change and retain its stable identity through publication retries.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Integration](../README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Bulkhead](../../Resilience/Bulkhead/README.md) | [Transactional Inbox](../TransactionalInbox/README.md) |
