# Pattern Comparison

Start with the part of the design that needs to vary. Object creation, interface compatibility, and collaboration call for different changes.

## Factory Method vs. Abstract Factory

- [Factory Method] lets a creator subclass choose the product used by an inherited workflow. Use it when the workflow is fixed and one product role varies.
- [Abstract Factory] passes a factory object to a client that needs several related product types, such as a button and a checkbox for one platform.

A Factory Method adds a creator subclass for each variation. An Abstract Factory centralizes matching products, and adding a new product type expands every factory's contract.

## Factory Method vs. Simple Factory

- Factory Method varies creation through an overridable method on a creator. Subclasses can extend creation independently of one another.
- [Simple Factory] uses a centralized switch to choose a receipt formatter. It suits a small, closed set of products.

A growing list of creation cases concentrates edits in the Simple Factory. Factory Method spreads them across creator subclasses and requires callers to choose or receive a creator.

## Builder vs. Factory Method

- [Builder] assembles one product over several steps. It suits a configurable computer with optional parts.
- Factory Method creates a product for an established workflow in one call. It suits selecting a notification type within an inherited delivery flow.

Builder makes incremental configuration legible and introduces a mutable construction phase. Factory Method attaches a product choice to the creator hierarchy.

## Strategy vs. State

- [Strategy] lets a caller select a policy, such as a payment method, and replace it independently of the context's history.
- [State] makes behavior depend on the context's current lifecycle state. Valid operations can trigger transitions that change the next operation's behavior.

Strategy keeps policy selection outside the payment operation. State places legal transitions alongside state-specific behavior, which can make the full lifecycle harder to see without a diagram or transition table.

## Strategy vs. Template Method

- Strategy delegates an operation to a composed object. One context can run different algorithms during its lifetime.
- [Template Method] keeps a sequence in a base class and delegates individual steps to subclasses. Use it when the step order is an invariant.

Strategy exposes a contract for the varying algorithm. Template Method reuses workflow code and couples subclasses to the base class's steps.

## Adapter vs. Facade

- [Adapter] translates a mismatched interface into a contract a client already uses. It suits a legacy provider that speaks a different amount format.
- [Facade] offers a task-oriented entry point to several subsystem objects. It suits coordinating a projector, sound system, and player.

An adapter must preserve the target contract's semantics. A facade reduces sequencing knowledge at call sites and can grow too broad if it absorbs subsystem logic.

## Adapter vs. Bridge

- Adapter integrates an interface that is already incompatible with a client.
- [Bridge] separates two planned dimensions of variation, such as remote controls and devices, through a shared implementation interface.

An adapter adds targeted translation for each legacy interface. A bridge introduces a second abstraction early and reduces the number of combined variants when both dimensions expand.

## Decorator vs. Proxy

- [Decorator] stacks optional behaviors around an object. Coffee add-ons contribute their own price and description.
- [Proxy] controls access to the underlying object. A lazy image proxy defers creation until the first display.

Both preserve the component interface. Decorator chains require attention to order. A proxy needs a clear policy for lifecycle, caching, or access.

## Observer vs. Mediator

- [Observer] lets subscribers react to events published by a subject. Stock price updates go to all interested subscribers.
- [Mediator] coordinates interactions among peers. A chat room controls who receives messages from each participant.

Observers make fan-out easy and require subscription lifecycle management. A mediator keeps peers decoupled and concentrates routing rules in one place.

## Command vs. Strategy

- [Command] represents a request and its parameters as an object, so it can be queued, recorded, or undone.
- Strategy represents a reusable policy for performing an operation with input supplied at invocation.

An undoable command must track the state needed to reverse a specific request. A strategy stays focused on how to compute or process its input.

## Composite vs. Decorator

- [Composite] contains multiple children so clients can treat individual items and groups uniformly. Directory sizes aggregate descendant sizes.
- Decorator wraps one component and augments its behavior. Wrappers can be composed in a chain.

Composite needs clear tree ownership rules. Decorator needs clear ordering rules when wrapper effects interact.

## Singleton vs. Static Class

- [Singleton] restricts creation to one instance in a given runtime type context. That instance can implement an interface or be passed explicitly as a dependency.
- A static class groups type-level members and has no instance to pass. It works well for pure utilities.

A singleton can defer initialization but makes dependencies harder to see when callers retrieve it globally. Static mutable state has similar sharing costs. Prefer explicit ownership when configuration must vary by tenant, test, or request.

## Repository vs. Unit of Work

- [Repository] gives business operations a way to load and save objects by identity.
- [Unit of Work] collects several changes so the store can accept them together or keep its prior state.

## Retry vs. Circuit Breaker

- [Retry] can repeat an eligible failure within a fixed attempt limit.
- [Circuit Breaker] pauses calls after repeated failures and probes for recovery after a cooldown.

Retry helps a request recover from a brief fault. A breaker protects subsequent requests when failures persist.

## Retry vs. Timeout

- [Retry] controls whether another eligible attempt is made.
- [Timeout] controls how long a caller waits for a response.

If a quote request retries, share an end-to-end time budget across its attempts. A timed-out request may still complete, so repeating work requires a safe retry policy.

## Bulkhead vs. Circuit Breaker

- [Bulkhead] limits how many operations each group can have in flight. A full lane can reject new work even when its service is healthy.
- [Circuit Breaker] blocks calls when observed failures make a dependency unlikely to respond successfully. A probe checks recovery.

Inventory can reach its capacity without consuming billing's slots. A breaker helps if inventory requests begin failing repeatedly.

## Observer vs. Publisher-Subscriber

- [Observer] puts subscriptions on the subject that reports its changes.
- [Publisher-Subscriber] puts subscriptions on a broker that routes a message by topic.

## Transactional Outbox vs. Transactional Inbox

- [Transactional Outbox] commits a producer's business update with the outgoing event. The relay can publish that event again after a failure.
- [Transactional Inbox] commits a consumer's business update with the incoming message ID. A redelivery with that ID leaves the local state as it is.

Together they address two different failure points in the trip from an order being placed to a warehouse reserving stock.

## Saga vs. Unit of Work

- [Saga] coordinates separately committed business steps and calls compensating actions if a later step fails.
- [Unit of Work] collects changes for one commit inside a transactional boundary.

Save related records in one store with a Unit of Work. Reach an outcome across independently owned ordering, inventory, and payment services with a Saga when suitable compensation exists.

## Try a choice

Imagine adding a payment method, making a legacy provider usable at checkout, and letting a receipt display subscribe to changes. These are three different pressures. Name the part that varies in each case, choose a pattern, and open the corresponding lesson to check where it puts that responsibility.

You can read this guide from **Compare Patterns** in the main menu. The terminal prints its Markdown as text.

[Repository home](../README.md) · [Pattern index](PATTERN_INDEX.md) · [Learning guide](LEARNING_GUIDE.md)

[Factory Method]: ../src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md
[Abstract Factory]: ../src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md
[Builder]: ../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md
[Strategy]: ../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md
[State]: ../src/DesignPatterns.Console/Patterns/Behavioral/State/README.md
[Template Method]: ../src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md
[Adapter]: ../src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md
[Facade]: ../src/DesignPatterns.Console/Patterns/Structural/Facade/README.md
[Bridge]: ../src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md
[Decorator]: ../src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md
[Proxy]: ../src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md
[Observer]: ../src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md
[Mediator]: ../src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md
[Command]: ../src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md
[Composite]: ../src/DesignPatterns.Console/Patterns/Structural/Composite/README.md
[Singleton]: ../src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md
[Simple Factory]: ../src/DesignPatterns.Console/Patterns/Application/SimpleFactory/README.md
[Repository]: ../src/DesignPatterns.Console/Patterns/Application/Repository/README.md
[Unit of Work]: ../src/DesignPatterns.Console/Patterns/Application/UnitOfWork/README.md
[Retry]: ../src/DesignPatterns.Console/Patterns/Resilience/Retry/README.md
[Circuit Breaker]: ../src/DesignPatterns.Console/Patterns/Resilience/CircuitBreaker/README.md
[Timeout]: ../src/DesignPatterns.Console/Patterns/Resilience/Timeout/README.md
[Bulkhead]: ../src/DesignPatterns.Console/Patterns/Resilience/Bulkhead/README.md
[Publisher-Subscriber]: ../src/DesignPatterns.Console/Patterns/Integration/PublisherSubscriber/README.md
[Transactional Outbox]: ../src/DesignPatterns.Console/Patterns/Integration/TransactionalOutbox/README.md
[Transactional Inbox]: ../src/DesignPatterns.Console/Patterns/Integration/TransactionalInbox/README.md
[Saga]: ../src/DesignPatterns.Console/Patterns/Integration/Saga/README.md
