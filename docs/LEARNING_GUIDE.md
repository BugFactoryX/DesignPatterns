# Design patterns learning guide

Start here if you can read a little C# and have never used a design pattern. A pattern is a way to organize responsibilities when the same design problem shows up in different programs.

Follow the lesson order below. Predict the output, run the example, and trace the calls from the runner into the source files. Then try the exercise and use the linked tests to check your reasoning.

> [!TIP]
> Run [Builder](../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) first. You can learn each C# concept when it appears in a lesson.

## Suggested lesson order

### Foundations

Build and copy objects, then learn to pass, translate, replace, and wrap a dependency. Use the C# sections below when a constructor or interface is new to you.

[Builder](../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) → [Prototype](../src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md) → [Facade](../src/DesignPatterns.Console/Patterns/Structural/Facade/README.md) → [Adapter](../src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) → [Strategy](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) → [Decorator](../src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) → [Proxy](../src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md)

### Object-oriented design

Use the same contracts to create object families, build trees, share objects, and coordinate several participants. Before moving on, pick one lesson and explain what the caller knows about each collaborator.

[Factory Method](../src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) → [Abstract Factory](../src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) → [Singleton](../src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md) → [Composite](../src/DesignPatterns.Console/Patterns/Structural/Composite/README.md) → [Bridge](../src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) → [Flyweight](../src/DesignPatterns.Console/Patterns/Structural/Flyweight/README.md) → [Iterator](../src/DesignPatterns.Console/Patterns/Behavioral/Iterator/README.md) → [Template Method](../src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md) → [Command](../src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md) → [Chain of Responsibility](../src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/README.md) → [Observer](../src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) → [Mediator](../src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md)

### Advanced patterns

Work through Strategy, Composite, Command, and Iterator first. Apply delegation and composition to state transitions, snapshots, expressions, and operations across item types.

[State](../src/DesignPatterns.Console/Patterns/Behavioral/State/README.md) → [Memento](../src/DesignPatterns.Console/Patterns/Behavioral/Memento/README.md) → [Interpreter](../src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/README.md) → [Visitor](../src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md)

## Classes and objects

A program uses object-oriented programming when it puts related state and operations behind object boundaries. For example, a builder owns a set of choices and produces a computer from those choices.

A class defines the data and operations of a type. An object is one instance created from that definition. A constructor establishes its initial state, and a property exposes a value such as the amount of memory.

```csharp
var builder = new ComputerBuilder("Office CPU");
var computer = builder.WithMemory(16).Build();
System.Console.WriteLine(computer.MemoryGb);
```

The builder holds the choices while you configure the computer. The finished record holds the choices used for that build. [Builder lesson](../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md)

## Interfaces and polymorphism

An interface describes what a caller can ask an object to do. Polymorphism lets the caller use different implementations through that shared contract. In Strategy, the context asks whichever `IPaymentStrategy` it holds to calculate the simulated payment.

```csharp
var context = new PaymentContext(new CreditCardPayment());
var card = context.Pay(100m);
context.SetStrategy(new BankTransferPayment());
var transfer = context.Pay(100m);
```

The method call stays the same and the chosen object determines the fee. Visitor builds on this idea with overloads, or methods that share a name and take different parameter types. [Strategy](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) · [Visitor](../src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md)

## Abstract classes and inheritance

A derived class inherits behavior from a base class. An abstract class can implement shared steps and require its subclasses to provide a missing step. In Factory Method, the base `NotificationSender.Send()` validates the request. The subclass supplies `CreateNotification()`.

```csharp
NotificationSender sender = new SmsSender();
var result = sender.Send("Your order is ready.");
```

Read Template Method next to see an entire processing sequence with a format-specific step. [Factory Method](../src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) · [Template Method](../src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md)

## Composition and encapsulation

Composition builds behavior by giving one object another object to use. A Decorator holds a coffee and adds to its description and cost. Encapsulation keeps decisions about an object's data inside the object. `Document` owns its paragraph list and defines how to make an independent copy through `Clone()`.

```csharp
ICoffee coffee = new Syrup(new Milk(new Espresso()));
System.Console.WriteLine(coffee.Description);
```

Trace the call from `Syrup` through `Milk` to `Espresso` and back. [Decorator](../src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) · [Prototype](../src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md)

### Choosing between composition and inheritance

Use composition when one part should be replaceable or when several additions need to work together. Strategy accepts a new payment policy at runtime, and Decorator combines add-ons through the same coffee contract.

Use inheritance for a stable shared workflow with a clear substitution contract. A Template Method processor always follows the same sequence and lets each concrete format fill in the extraction step.

## Dependency injection

Injecting a dependency means supplying an object a class needs, usually when constructing that class. In Bridge, the runner decides which device the remote controls. `RemoteControl` uses that device through `IDevice`.

```csharp
IDevice television = new Television();
var remote = new RemoteControl(television);
remote.TogglePower();
```

The caller can also supply a radio. Both devices follow the same contract. [Bridge](../src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md)

## SOLID in practice

| Principle | Question to ask | Example in this repository |
|---|---|---|
| Single responsibility | What kind of change should lead me to this class? | [Strategy](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) separates shared payment validation from individual fee formulas. |
| Open/closed | Can a new case use the existing contract? | A new `IPaymentStrategy` can work with the same `PaymentContext.Pay()` entry point. |
| Liskov substitution | Does each implementation honor what the caller expects? | [Proxy](../src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md) lets a caller use either an `ImageProxy` or a `BitmapImage` through `IImage.Display()`. |
| Interface segregation | Which operations does this caller actually need? | `IImage` exposes the single operation a display caller needs. [Image contract](../src/DesignPatterns.Console/Patterns/Structural/Proxy/IImage.cs) |
| Dependency inversion | Can a high-level operation depend on a contract? | [Bridge](../src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) lets a remote depend on `IDevice`, which a television or radio can implement. |

## Coupling and cohesion

Coupling describes how many details one part must know about another. An Adapter confines details of the legacy payment API to one place. Cohesion describes how closely a component's responsibilities belong together. The Facade groups the steps for starting and ending a movie session while its devices continue to manage their own state. [Adapter](../src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) · [Facade](../src/DesignPatterns.Console/Patterns/Structural/Facade/README.md)

## Clean code and common anti-patterns

Make the next change easy to locate and verify. In Strategy, `PaymentContext.Pay` validates the amount and returns a `PaymentReceipt`. The chosen strategy calculates the fee, and the runner prints the result. Read the [context](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/PaymentContext.cs), then find the [test that switches strategies](../tests/DesignPatterns.Tests/Behavioral/StrategyTests.cs).

| What to watch for | Start here |
|---|---|
| A god object that validates inputs, coordinates every operation, and formats the result | Find the decisions that can stay with their owning objects. Facade coordinates a movie session and lets each device manage its own state. |
| Hidden global state that makes unrelated callers depend on one mutable object | Make the dependency visible at the call site. The Singleton lesson uses one immutable configuration so callers can observe shared identity safely. |
| Shotgun surgery, where a new case forces the same edit across several files | Identify the change that keeps repeating. A fee formula in Strategy has one implementation and a test. |
| Speculative abstractions with a single foreseeable case | Try the direct solution in a lesson and identify a real change that would justify another role. |

## Design patterns and architectural patterns

Design patterns describe a collaboration among objects, such as a context delegating to a payment strategy. Architectural patterns shape larger parts of a system, including how components communicate and where responsibilities live. Here, the architecture separates the catalog, console presentation, and pattern examples inside one executable project. [Project architecture](ARCHITECTURE.md)

## Choosing a pattern

| If the code needs to… | Explore |
|---|---|
| Configure one object through readable steps | [Builder](../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) |
| Build a compatible family of objects | [Abstract Factory](../src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) |
| Connect a caller to a mismatched interface | [Adapter](../src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) |
| Choose one of several exchangeable algorithms | [Strategy](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) |
| Let multiple consumers react to a change | [Observer](../src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) |

## Keeping the design small

Start with the direct C# version. Identify a specific change that makes it hard to maintain, such as adding a second pricing method or keeping a history of edits. Add the roles that solve that problem and keep the result observable. A direct call or a short conditional often works well when the operation stays small and fixed.

> [!NOTE]
> Similar-looking patterns can solve different problems. An Adapter changes the contract a caller sees, while a Proxy keeps it and controls access. Use [the comparison guide](PATTERN_COMPARISON.md) to work through more decisions like this.

## Modern lesson order

After the classic exercises, choose a category under **Modern Design Patterns** in the console. These 15 examples apply the same C# ideas to application boundaries, failure handling, and messaging. They run with local data and simulated dependencies.

1. Follow decisions and data through [Simple Factory](../src/DesignPatterns.Console/Patterns/Application/SimpleFactory/README.md), [Result](../src/DesignPatterns.Console/Patterns/Application/Result/README.md), [Repository](../src/DesignPatterns.Console/Patterns/Application/Repository/README.md), and [Unit of Work](../src/DesignPatterns.Console/Patterns/Application/UnitOfWork/README.md).
2. Shape queries with [Specification](../src/DesignPatterns.Console/Patterns/Application/Specification/README.md), separate reads and writes in [CQRS](../src/DesignPatterns.Console/Patterns/Application/CQRS/README.md), then trace invalidation in [Cache-Aside](../src/DesignPatterns.Console/Patterns/Application/CacheAside/README.md).
3. Observe which failures lead to [Retry](../src/DesignPatterns.Console/Patterns/Resilience/Retry/README.md), when a [Circuit Breaker](../src/DesignPatterns.Console/Patterns/Resilience/CircuitBreaker/README.md) blocks calls, and how [Publisher-Subscriber](../src/DesignPatterns.Console/Patterns/Integration/PublisherSubscriber/README.md) routes events by topic.
4. Give a shipping quote a deadline in [Timeout](../src/DesignPatterns.Console/Patterns/Resilience/Timeout/README.md), then fill one service's capacity and watch the other keep working in [Bulkhead](../src/DesignPatterns.Console/Patterns/Resilience/Bulkhead/README.md).
5. Trace a repeated event from [Transactional Outbox](../src/DesignPatterns.Console/Patterns/Integration/TransactionalOutbox/README.md) to the kind of deduplication shown in [Transactional Inbox](../src/DesignPatterns.Console/Patterns/Integration/TransactionalInbox/README.md). Run each example independently and compare where it commits the message ID.
6. Run [Saga](../src/DesignPatterns.Console/Patterns/Integration/Saga/README.md) and predict the final checkout state when payment succeeds but confirmation and the refund fail.

[Repository home](../README.md) · [Learning path](../README.md#learning-path) · [Pattern index](PATTERN_INDEX.md) · [Documentation](README.md)
