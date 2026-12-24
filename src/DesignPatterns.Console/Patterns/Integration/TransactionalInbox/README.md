# Transactional Inbox

## Pattern Overview

A warehouse may receive the same fulfillment message twice. Store its unique ID with the stock change so the second delivery has the same business outcome as the first.

**Category** [Integration](../README.md)

## Difficulty

🔴 **Advanced**. Follow message identity, stock, and the commit that ties them together.

## Prerequisites

Be comfortable reading records and checking membership in a collection. Read Transactional Outbox first for an example of repeated delivery with a stable ID, then follow how committing the stock change and processed ID together makes that delivery safe to handle again. [Transactional Outbox](../TransactionalOutbox/README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order)

## Intent

Make local message processing idempotent. Given the same already-applied message, processing it again leaves the stock count unchanged.

## The Problem

A fulfillment event says to deduct three units. If a broker repeats the event after the warehouse commits the deduction, applying it twice corrupts the stock count.

## Real-World Analogy

A warehouse clerk files a numbered delivery slip only when the stock book is updated. A repeated slip can be recognized by its number instead of deducting stock again.

## Without the Pattern

Deduct the units on every delivery. Keeping a separate list of seen messages helps only while the stock change and that list stay in sync. Recording an ID before updating stock can also prevent a needed retry after a failed update.

```csharp
availableUnits -= message.Quantity;
```

## With the Pattern

`FulfillmentInbox.Process` checks the message ID for prior completion and verifies the requested quantity. It builds one snapshot that both deducts the units and records the ID. Insufficient stock or an interrupted commit leaves the message eligible for a retry. The inbox reports the typed result as Applied, Duplicate, or InsufficientStock.

```csharp
var inbox = new FulfillmentInbox(availableUnits: 4);
var message = new FulfillmentMessage(MessageId: 9001, Quantity: 3);
var first = inbox.Process(message);
var repeated = inbox.Process(message);
```

`first` is Applied and `repeated` is Duplicate. The remaining stock is one unit after either call.

The optional `beforeCommit` callback can inspect the current snapshot and simulate a write failure. An attempt to restock or apply another message on the same inbox from that callback throws `InvalidOperationException` before the nested write. If the callback throws, the inbox keeps the previous snapshot and can retry the message later.

[Full runnable example](TransactionalInboxExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    TransactionalInboxExample ..> FulfillmentInbox : receives and retries
    FulfillmentInbox ..> FulfillmentMessage : reads identity and quantity
    FulfillmentInbox ..> InboxOutcome : returns
    FulfillmentInbox *-- InboxState : commits one snapshot
```

## Sequence Diagram

```mermaid
sequenceDiagram
    participant Delivery as Simulated delivery
    participant Inbox as Fulfillment inbox
    Delivery->>Inbox: Process 9001 for three units
    Inbox-->>Delivery: Insufficient stock
    Note over Inbox: Stock is two and the ID is absent
    Delivery->>Inbox: Restock two units
    Delivery->>Inbox: Retry message 9001
    Inbox->>Inbox: Commit stock of one and ID 9001
    Inbox-->>Delivery: Applied
    Delivery->>Inbox: Deliver message 9001 again
    Inbox-->>Delivery: Duplicate
```

## File-by-File Explanation

The `TransactionalInbox` folder contains the runner and its participating types. Start with [FulfillmentInbox.cs](FulfillmentInbox.cs) and follow the duplicate check, stock validation, and snapshot commit.

| File | Role and responsibility |
| --- | --- |
| [TransactionalInboxExample.cs](TransactionalInboxExample.cs) | Receives a fulfillment message, replenishes stock, and simulates a replay. |
| [FulfillmentMessage.cs](FulfillmentMessage.cs) | Carries a stable message ID and the number of units to deduct. |
| [FulfillmentInbox.cs](FulfillmentInbox.cs) | Checks input, records successful processing, and keeps stock and IDs in one snapshot. |
| [InboxOutcome.cs](InboxOutcome.cs) | Names the outcomes for success, duplicate delivery, and insufficient stock. |

## Step-by-Step Execution

1. Receive message 9001 for three units with only two units in stock. No processing ID is saved.
2. Restock two units and retry message 9001. Processing leaves one unit and records the successful ID.
3. Receive ID 9001 again. The inbox recognizes the prior success and keeps one unit in stock.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run "Transactional Inbox"
```

## Expected Output

```text
Scenario: Handling a repeated fulfillment message
Delivery 9001: InsufficientStock. Stock 2, processed 0.
Retry 9001: Applied. Stock 1, processed 1.
Redelivery 9001: Duplicate. Stock 1, processed 1.
```

## Unit Tests Explained

The tests verify deduplication by ID, distinguish equal payloads with different IDs, and check retries after insufficient stock and a failed snapshot commit. They also verify that invalid IDs or quantities leave both kinds of state unchanged. Callback tests cover rejected writes and retry on the same inbox and successful processing on another inbox. [TransactionalInboxTests.cs](../../../../../tests/DesignPatterns.Tests/Integration/TransactionalInboxTests.cs)

## Advantages and Disadvantages

| Advantage | Trade-off |
| --- | --- |
| Retries after success preserve the business result. | Processed IDs need a retention policy consistent with how far back delivery can replay. |
| A failed local commit leaves the event eligible for reprocessing. | Production consumers need transactional storage and safe handling of simultaneous deliveries. |

## When to Use

Use an inbox when a consumer receives potentially repeated deliveries and needs a local update such as a stock deduction to take effect once per message ID.

## When Not to Use

Use a naturally idempotent local operation when it already protects the complete business effect. Storing a separate ID adds cost if applying the same input again has the same outcome by design.

## Simulation and Production

This single-threaded example keeps its stock and success IDs in memory. Both disappear on restart. A durable inbox uses the same transaction for processed IDs and consumer-owned state, often with a uniqueness constraint scoped to the consumer. Its guarantee covers that local transaction. External effects such as a payment or email require their own idempotency key or reliable handoff. [Idempotent Consumer pattern](https://microservices.io/patterns/communication-style/idempotent-consumer.html)

## Real-World Use Cases

Warehouse deductions from redelivered fulfillment events, order status consumers, and local accounting event processing with stable message identities.

## Common Beginner Mistakes

Recording the message ID in a separate commit can prevent a retry even when the stock change failed. Update both parts in the same transaction.

## Practical Exercise

Deliver a second message with the same quantity and a new ID after restocking. Check that the ID, rather than the payload alone, determines whether the inbox treats a delivery as new.

## Related Patterns

[Transactional Outbox](../TransactionalOutbox/README.md) keeps outgoing event data alongside a producer's commit. [Publisher-Subscriber](../PublisherSubscriber/README.md) routes events to independent receivers. Compare [Outbox and Inbox](../../../../../docs/PATTERN_COMPARISON.md#transactional-outbox-vs-transactional-inbox).

## Summary

Record a processed message ID and its local business effect in one commit so redelivery preserves the result.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Integration](../README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Transactional Outbox](../TransactionalOutbox/README.md) | [Saga](../Saga/README.md) |
