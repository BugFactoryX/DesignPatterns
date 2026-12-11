# Pattern catalog roadmap

The catalog is complete with 38 runnable patterns. The 23 classic Gang of Four patterns live in Creational, Structural, and Behavioral. The 15 modern lessons live in Application & Data, Resilience, and Integration.

## Current learning path

Begin with Builder, Decorator, and Strategy. Follow the [classic lesson order](LEARNING_GUIDE.md#suggested-lesson-order) to learn object creation, composition, and collaboration. Continue with the [modern lesson order](LEARNING_GUIDE.md#modern-lesson-order) and use the [pattern index](PATTERN_INDEX.md) to find any runnable example.

## Implemented modern examples

| Category | Runnable lessons |
| --- | --- |
| [Application & Data](../src/DesignPatterns.Console/Patterns/Application/README.md) | Simple Factory, Result, Repository, Unit of Work, Specification, CQRS, Cache-Aside |
| [Resilience](../src/DesignPatterns.Console/Patterns/Resilience/README.md) | Retry, Circuit Breaker, Timeout, Bulkhead |
| [Integration](../src/DesignPatterns.Console/Patterns/Integration/README.md) | Publisher-Subscriber, Transactional Outbox, Transactional Inbox, Saga |

## Completed modern expansion

The first batch introduced application and data boundaries, transient failures, and topic-based messaging. The final batch adds time and capacity limits and shows how to handle redelivery or partially completed business operations.

| Order and category | Lesson and simulation | Checks and exercise |
| --- | --- | --- |
| 11. [Timeout](../src/DesignPatterns.Console/Patterns/Resilience/Timeout/README.md) | Give a simulated shipping quote a deadline and observe a late result. | Move completion just before the deadline and predict the response. |
| 12. [Bulkhead](../src/DesignPatterns.Console/Patterns/Resilience/Bulkhead/README.md) | Give inventory and billing separate execution limits. | Fill inventory capacity and check that billing still finishes. |
| 13. [Transactional Outbox](../src/DesignPatterns.Console/Patterns/Integration/TransactionalOutbox/README.md) | Commit an order with its event and publish it through a relay. | Interrupt the relay after publication and follow the repeated ID. |
| 14. [Transactional Inbox](../src/DesignPatterns.Console/Patterns/Integration/TransactionalInbox/README.md) | Commit the stock change together with the processed ID. | Retry after restocking and replay the successful message. |
| 15. [Saga](../src/DesignPatterns.Console/Patterns/Integration/Saga/README.md) | Coordinate checkout and compensate completed steps in reverse order. | Reject a different step and predict the final stock and payment state. |

For the integration exercises, show the delivery and failure assumptions next to the scenario. The in-memory examples illustrate transactions, retries, and compensation. Durable storage, restarts, broker acknowledgments, and multi-process delivery guarantees require infrastructure and separate verification.

## Final structure

The existing console and xUnit projects contain the full catalog. Pattern categories and their examples live under `src/DesignPatterns.Console/Patterns/`.

```text
Patterns/
├── Creational/
├── Structural/
├── Behavioral/
├── Application/
│   ├── SimpleFactory/
│   ├── Result/
│   ├── Repository/
│   ├── UnitOfWork/
│   ├── Specification/
│   ├── CQRS/
│   └── CacheAside/
├── Resilience/
│   ├── Retry/
│   ├── CircuitBreaker/
│   ├── Timeout/
│   └── Bulkhead/
└── Integration/
    ├── PublisherSubscriber/
    ├── TransactionalOutbox/
    ├── TransactionalInbox/
    └── Saga/
```

The test project mirrors all six categories. Match namespaces to their feature folders and keep sample data, domain types, and fixtures local to each example. Application & Data examples use the `Application` folder.

## Fit with the existing console

1. Register each complete example once in [PatternRegistry](../src/DesignPatterns.Console/Common/PatternRegistry.cs). The menu and CLI share the catalog, and the menu derives its counts from the runners.
2. Keep the [runner contract](../src/DesignPatterns.Console/Common/IPatternExample.cs) and injected console. Keep pattern roles independent of Spectre.Console and write demo results through the supplied line writer.
3. Keep the existing CLI names, exit codes, and failure isolation. Verify each new guide at the exact folder case used by [the renderer](../src/DesignPatterns.Console/Presentation/PatternRenderer.cs) in build and publish output.
4. Drive resilience scenarios with scripted outcomes and controllable time. Use the existing asynchronous runner contract and document who owns each task, deadline, and cancellation token. [Async rules](engineering-guidelines.md#async-and-cancellation-management)

## When a lesson is ready

- The runner executes from the menu and CLI. Its [lesson](PATTERN_TEMPLATE.md) explains the problem, direct approach, participating C# types, actual output, and a practical situation where the design helps.
- The lesson includes an accurate UML class diagram, a hands-on exercise, and a concrete situation where the direct solution is enough. Add a sequence diagram when a failure or delivery order is easier to understand as a timeline.
- The fixture verifies the defining contract and a meaningful failure or boundary. Use controlled inputs so results can be repeated without a database, broker, external service, or real delay.
- Update the catalog, learning guide, and packaged-guide checks. Verify existing GoF behavior and the new batch with Release tests, the full smoke run, publishing, and Markdown link checks.

The modern lessons draw on established descriptions of the patterns. [Fowler's Repository](https://martinfowler.com/eaaCatalog/repository.html) · [Unit of Work](https://martinfowler.com/eaaCatalog/unitOfWork.html) · [Microsoft's cloud design patterns](https://learn.microsoft.com/en-us/azure/architecture/patterns/) · [Transactional Outbox pattern](https://microservices.io/patterns/data/transactional-outbox.html)

[Project home](../README.md) · [Architecture](ARCHITECTURE.md) · [Learning guide](LEARNING_GUIDE.md)
