# Integration patterns

Learn how independently owned parts exchange events and coordinate orders. Run each lesson independently. The examples use in-memory state and simulated delivery so you can reproduce the failure cases from a local console.

| Lesson | Follow the runner |
| --- | --- |
| [Publisher-Subscriber](PublisherSubscriber/README.md) | [Follow shipping and inventory messages through their topics](PublisherSubscriber/PublisherSubscriberExample.cs). |
| [Transactional Outbox](TransactionalOutbox/README.md) | [Save an order with a pending event and observe a duplicate publication](TransactionalOutbox/TransactionalOutboxExample.cs). |
| [Transactional Inbox](TransactionalInbox/README.md) | [Retry a fulfillment delivery and recognize the same ID on redelivery](TransactionalInbox/TransactionalInboxExample.cs). |
| [Saga](Saga/README.md) | [Complete checkout or inspect the state after compensation](Saga/SagaExample.cs). |

[Back to categories](../README.md) · [Integration tests](../../../../tests/DesignPatterns.Tests/Integration/README.md)
