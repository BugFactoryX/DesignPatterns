# Integration patterns

Learn to separate a producer from the consumers of its messages. Start with [Publisher-Subscriber](PublisherSubscriber/README.md), where the [runner](PublisherSubscriber/PublisherSubscriberExample.cs) dispatches a shipment and publishes an inventory update. Trace both topics through the broker to see which subscribers receive each message.

The example delivers messages synchronously in memory. Transactional Outbox, Transactional Inbox, and Saga are planned in the [roadmap](../../../../docs/ROADMAP.md#planned-examples).

[Back to categories](../README.md) · [Integration tests](../../../../tests/DesignPatterns.Tests/Integration/README.md)
