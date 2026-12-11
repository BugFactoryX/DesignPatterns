# Pattern catalog roadmap

The console currently runs 23 classic Gang of Four examples in the Creational, Structural, and Behavioral categories. The target is 38 runnable examples after two additions. The 15 topics on this page are planned.

## Current learning path

Begin with Builder, Decorator, and Strategy. Follow the [23-lesson order](LEARNING_GUIDE.md#suggested-lesson-order) to learn object creation, composition, and collaboration. Use the [pattern index](PATTERN_INDEX.md) to find any classic lesson or runner.

## First batch · 10 examples

Teach application boundaries first, then show what happens when an operation can fail or publishes an event. Completing this batch would bring the catalog to 33 examples.

| Order and category | Lesson and simulation | Checks and exercise |
| --- | --- | --- |
| 1. Simple Factory · Application | Create a receipt formatter for a known format through one selection method. Compare that central choice with the creator hook in [Factory Method](../src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md). | Check the selected formatter and an unsupported choice. Try adding a format and tracing the one selection point it changes. |
| 2. Result · Application | Return a typed success or expected validation failure when placing a sample order. The caller can explain the failure using the result's reason. | Check both outcomes and verify that a rejected order leaves data unchanged. Handle a second validation case at the call site. |
| 3. Repository · Application | Load and save a sample order by identity through a feature-specific contract backed by an in-memory collection. | Check save, lookup, and missing orders. Substitute another in-memory store in the fixture and run the same use case. |
| 4. Unit of Work · Application | Stage an order and an inventory change together. Commit both to the simulated store or discard both. | Check successful commit, rollback, and a rejected commit that leaves the previous state intact. Add a second staged operation and predict its visibility. |
| 5. Specification · Application | Combine two business predicates to select orders eligible for shipping. | Check each predicate and their combination. Reuse an eligibility rule in a second query. |
| 6. CQRS · Application | Use a command to record a shipment and a query to read a shipment summary. Both use a shared in-memory store with immediate visibility. | Check that the command changes state and that the query leaves it intact. Add a second read view. |
| 7. Cache-Aside · Application | Read a product price from a cache, load from the store on a miss, and invalidate the entry after a successful update. | Check that the second read avoids the store and an update triggers a fresh lookup. Trace a failed store read and check that it leaves the cache empty for that key. |
| 8. Retry · Resilience | Use a scripted stock lookup that can fail transiently. Bound the total attempts and stop on permanent failure. Model the delay policy with a deterministic clock or recorded schedule. | Check recovery, exhaustion, permanent failure, and the number of attempts. Alter the script to see when retrying is useful. |
| 9. Circuit Breaker · Resilience | Model closed, open, and half-open states around a scripted shipping quote. Advance an injected clock to allow a probe after the cooldown. | Check threshold crossing, rejection while open, and recovery after a successful probe. Change the outcome of that probe. |
| 10. Publisher-Subscriber · Integration | Publish a shipment event by topic through an in-memory broker. Subscribers choose topics independently of the publisher. | Check delivery to matching subscribers and isolation from other topics. Add a subscriber without editing the publisher. |

Read rows 1–7 after the classic factory and collaboration lessons. Study Retry before Circuit Breaker to distinguish repeated attempts from temporarily declining calls. Read [Observer](../src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) before Publisher-Subscriber to follow direct subscriptions before working with topics.

## Second batch · 5 examples

Add time and capacity limits before workflows that must tolerate redelivery or partial completion. Completing this batch would bring the catalog to 38 examples.

| Order and category | Lesson and simulation | Checks and exercise |
| --- | --- | --- |
| 11. Timeout · Resilience | Give a simulated lookup a deadline. Use controlled timing to demonstrate on-time completion, a late result, and cooperative cancellation. | Verify that a late result is ignored and that caller cancellation stays distinguishable from a timeout. Change the deadline and predict the outcome. |
| 12. Bulkhead · Resilience | Give two kinds of work independent capacity in a small simulated executor. Fill one lane and submit work to the other. | Check that the second lane still makes progress and that releasing a slot frees capacity. Change one lane's limit. |
| 13. Transactional Outbox · Integration | Stage a state change and an outgoing event together. A separate relay attempts to send pending events and records success. | Check rollback, relay failure, and retry. Simulate an interrupted relay and predict why a consumer might receive the same message again. |
| 14. Transactional Inbox · Integration | Receive a message with an identifier and record that identifier atomically with the simulated business update. | Check that duplicate delivery has one business effect and that a failed attempt can be tried again. Replay the same message after success. |
| 15. Saga · Integration | Orchestrate stock reservation and payment with compensating actions. A later failure triggers compensations for completed steps in reverse order. | Check success, compensation order, and a reported compensation failure. Introduce a failure at another step and predict which operation must be compensated. |

For the integration exercises, show the delivery and failure assumptions next to the scenario. The in-memory examples illustrate transactions, retries, and compensation. Durable storage, restarts, broker acknowledgments, and multi-process delivery guarantees require infrastructure and separate verification.

## Proposed structure

Keep the existing console and xUnit projects. Add a folder only when its first runnable example is ready. This is the intended final layout under `src/DesignPatterns.Console/Patterns/`.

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

Mirror the three new categories under `tests/DesignPatterns.Tests/`. Match namespaces to their feature folders and keep sample data, domain types, and fixtures local to each example. The App and Data lessons belong to the `Application` category.

## Fit with the existing console

1. Expand [PatternCategory](../src/DesignPatterns.Console/Common/PatternCategory.cs) as each new category gains its first runner. Keep the three GoF categories together in the menu and give the application, resilience, and integration groups their own entries. Preserve the existing category values and names.
2. Keep the [runner contract](../src/DesignPatterns.Console/Common/IPatternExample.cs), explicit [registry](../src/DesignPatterns.Console/Common/PatternRegistry.cs), and injected console as the shared entry points. Register each complete example once. Keep pattern roles independent of Spectre.Console and send their visible results through the supplied line writer.
3. Keep `--list`, `--run`, and `--run-all` on the same catalog. Existing names, result codes, and failure isolation continue to apply. Counts grow only when examples ship. Update the menu, registry, and CLI assertions together as the shipped catalog grows.
4. Extend [the guide lookup](../src/DesignPatterns.Console/Presentation/PatternRenderer.cs) to account for the hyphens in Cache-Aside and Publisher-Subscriber. Test the exact folder case for those names and CQRS in the packaged application. Reuse the existing [Markdown copy rules](../src/DesignPatterns.Console/DesignPatterns.Console.csproj).
5. Drive resilience scenarios with scripted outcomes and controllable time. If an example needs asynchronous execution, document who owns the task, deadline, and cancellation token. Review any change to the shared runner contract before implementing it and avoid blocking on tasks. [Async rules](engineering-guidelines.md#async-and-cancellation-management)

## When a lesson is ready

- The runner executes from the menu and CLI. Its [lesson](PATTERN_TEMPLATE.md) explains the problem, direct approach, participating C# types, actual output, and a practical situation where the design helps.
- The lesson includes an accurate UML class diagram, a hands-on exercise, and a concrete situation where the direct solution is enough. Add a sequence diagram when a failure or delivery order is easier to understand as a timeline.
- The fixture verifies the defining contract and a meaningful failure or boundary. Use controlled inputs so results can be repeated without a database, broker, external service, or real delay.
- Update the catalog, learning guide, and packaged-guide checks. Verify existing GoF behavior and the new batch with Release tests, the full smoke run, publishing, and Markdown link checks.

The proposed examples draw on [Fowler's Repository](https://martinfowler.com/eaaCatalog/repository.html) and [Unit of Work](https://martinfowler.com/eaaCatalog/unitOfWork.html), [Microsoft's cloud design patterns](https://learn.microsoft.com/en-us/azure/architecture/patterns/), and the [Transactional Outbox pattern](https://microservices.io/patterns/data/transactional-outbox.html).

[Project home](../README.md) · [Architecture](ARCHITECTURE.md) · [Learning guide](LEARNING_GUIDE.md)
