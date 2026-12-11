# Integration tests

- [PublisherSubscriberTests.cs](PublisherSubscriberTests.cs) records the messages that each subscriber receives. It checks topic isolation, independent delivery, and subscriptions added during publication.
- [TransactionalOutboxTests.cs](TransactionalOutboxTests.cs) checks failed commits, publication retries, and redelivery with the same ID after a marker save fails.
- [TransactionalInboxTests.cs](TransactionalInboxTests.cs) checks local deduplication, stock changes, and retry after insufficient stock or commit failure.
- [SagaTests.cs](SagaTests.cs) checks the checkout order, which steps are compensated, compensation order, and the final stock and payment state after a failed refund.

[Test project](../README.md) · [Integration lessons](../../../src/DesignPatterns.Console/Patterns/Integration/README.md)
