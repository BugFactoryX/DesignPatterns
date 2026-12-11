# Pattern catalog roadmap

The console runs 33 examples. The 23 classic Gang of Four patterns stay in Creational, Structural, and Behavioral. The first 10 modern patterns live in Application & Data, Resilience, and Integration. Five planned examples will bring the catalog to 38.

## Current learning path

Begin with Builder, Decorator, and Strategy. Follow the [classic lesson order](LEARNING_GUIDE.md#suggested-lesson-order) to learn object creation, composition, and collaboration. Continue with the [modern lesson order](LEARNING_GUIDE.md#modern-lesson-order) and use the [pattern index](PATTERN_INDEX.md) to find any runnable example.

## Implemented modern examples

| Category | Runnable lessons |
| --- | --- |
| [Application & Data](../src/DesignPatterns.Console/Patterns/Application/README.md) | Simple Factory, Result, Repository, Unit of Work, Specification, CQRS, Cache-Aside |
| [Resilience](../src/DesignPatterns.Console/Patterns/Resilience/README.md) | Retry, Circuit Breaker |
| [Integration](../src/DesignPatterns.Console/Patterns/Integration/README.md) | Publisher-Subscriber |

## Planned examples

Add time and capacity limits before workflows that must tolerate redelivery or partial completion. Completing this batch would bring the catalog to 38 examples.

| Order and category | Lesson and simulation | Checks and exercise |
| --- | --- | --- |
| 11. Timeout · Resilience | Give a simulated lookup a deadline. Use controlled timing to demonstrate on-time completion, a late result, and cooperative cancellation. | Verify that a late result is ignored and that caller cancellation stays distinguishable from a timeout. Change the deadline and predict the outcome. |
| 12. Bulkhead · Resilience | Give two kinds of work independent capacity in a small simulated executor. Fill one lane and submit work to the other. | Check that the second lane still makes progress and that releasing a slot frees capacity. Change one lane's limit. |
| 13. Transactional Outbox · Integration | Stage a state change and an outgoing event together. A separate relay attempts to send pending events and records success. | Check rollback, relay failure, and retry. Simulate an interrupted relay and predict why a consumer might receive the same message again. |
| 14. Transactional Inbox · Integration | Receive a message with an identifier and record that identifier atomically with the simulated business update. | Check that duplicate delivery has one business effect and that a failed attempt can be tried again. Replay the same message after success. |
| 15. Saga · Integration | Orchestrate stock reservation and payment with compensating actions. A later failure triggers compensations for completed steps in reverse order. | Check success, compensation order, and a reported compensation failure. Introduce a failure at another step and predict which operation must be compensated. |

For the integration exercises, show the delivery and failure assumptions next to the scenario. The in-memory examples illustrate transactions, retries, and compensation. Durable storage, restarts, broker acknowledgments, and multi-process delivery guarantees require infrastructure and separate verification.

## Final structure

Keep the existing console and xUnit projects. This is the target layout under `src/DesignPatterns.Console/Patterns/`. The five planned pattern folders will be added with their runnable examples.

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
4. Drive resilience scenarios with scripted outcomes and controllable time. If an example needs asynchronous execution, document who owns the task, deadline, and cancellation token. Review any change to the shared runner contract before implementing it and avoid blocking on tasks. [Async rules](engineering-guidelines.md#async-and-cancellation-management)

## When a lesson is ready

- The runner executes from the menu and CLI. Its [lesson](PATTERN_TEMPLATE.md) explains the problem, direct approach, participating C# types, actual output, and a practical situation where the design helps.
- The lesson includes an accurate UML class diagram, a hands-on exercise, and a concrete situation where the direct solution is enough. Add a sequence diagram when a failure or delivery order is easier to understand as a timeline.
- The fixture verifies the defining contract and a meaningful failure or boundary. Use controlled inputs so results can be repeated without a database, broker, external service, or real delay.
- Update the catalog, learning guide, and packaged-guide checks. Verify existing GoF behavior and the new batch with Release tests, the full smoke run, publishing, and Markdown link checks.

The proposed examples draw on [Fowler's Repository](https://martinfowler.com/eaaCatalog/repository.html) and [Unit of Work](https://martinfowler.com/eaaCatalog/unitOfWork.html), [Microsoft's cloud design patterns](https://learn.microsoft.com/en-us/azure/architecture/patterns/), and the [Transactional Outbox pattern](https://microservices.io/patterns/data/transactional-outbox.html).

[Project home](../README.md) · [Architecture](ARCHITECTURE.md) · [Learning guide](LEARNING_GUIDE.md)
