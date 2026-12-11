# Pattern Index

Use the catalog to find a pattern by name or category. For a first pass through the examples, follow the [learning path](../README.md#learning-path) and run each example before opening its lesson.

Each guide explains the problem, direct approach, implementation, and consequences. The source link opens the runner that assembles the domain objects.

## Classic design patterns

| Pattern | Category | Description | Difficulty | Documentation | Source |
|---|---|---|---|---|---|
| Abstract Factory | Creational | Creates related products through a family-specific factory. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/AbstractFactoryExample.cs) |
| Builder | Creational | Assembles a configurable computer through named construction steps. | 🟢 Beginner | [Guide](../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Creational/Builder/BuilderExample.cs) |
| Factory Method | Creational | Lets creator subclasses choose the product used by a shared workflow. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/FactoryMethodExample.cs) |
| Prototype | Creational | Creates a new document by copying an existing document and its paragraphs. | 🟢 Beginner | [Guide](../src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Creational/Prototype/PrototypeExample.cs) |
| Singleton | Creational | Provides one lazily initialized, thread-safe application configuration. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Creational/Singleton/SingletonExample.cs) |
| Adapter | Structural | Translates a payment contract into the interface of a legacy provider. | 🟢 Beginner | [Guide](../src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Structural/Adapter/AdapterExample.cs) |
| Bridge | Structural | Lets remote controls and devices vary independently through a shared device contract. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Structural/Bridge/BridgeExample.cs) |
| Composite | Structural | Treats files and directories uniformly in a recursive hierarchy. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Structural/Composite/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Structural/Composite/CompositeExample.cs) |
| Decorator | Structural | Adds coffee options by wrapping a drink through the same component interface. | 🟢 Beginner | [Guide](../src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Structural/Decorator/DecoratorExample.cs) |
| Facade | Structural | Coordinates home theater devices through a small task-oriented interface. | 🟢 Beginner | [Guide](../src/DesignPatterns.Console/Patterns/Structural/Facade/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Structural/Facade/FacadeExample.cs) |
| Flyweight | Structural | Shares immutable tree types while each tree stores its own position. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Structural/Flyweight/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Structural/Flyweight/FlyweightExample.cs) |
| Proxy | Structural | Uses an image stand-in to defer loading until the first display. | 🟢 Beginner | [Guide](../src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Structural/Proxy/ProxyExample.cs) |
| Chain of Responsibility | Behavioral | Passes an approval request along linked handlers until one can decide. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/ChainOfResponsibilityExample.cs) |
| Command | Behavioral | Represents editor actions as objects that can be executed and undone. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/Command/CommandExample.cs) |
| Interpreter | Behavioral | Evaluates arithmetic expressions by giving each syntax node its own rules. | 🔴 Advanced | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/InterpreterExample.cs) |
| Iterator | Behavioral | Traverses a playlist through independent cursors that hide the underlying collection. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/Iterator/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/Iterator/IteratorExample.cs) |
| Mediator | Behavioral | Routes messages through a chat room so participants can communicate without peer dependencies. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/Mediator/MediatorExample.cs) |
| Memento | Behavioral | Captures editor state as an opaque snapshot that can be restored later. | 🔴 Advanced | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/Memento/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/Memento/MementoExample.cs) |
| Observer | Behavioral | Notifies subscribed displays when a stock price changes. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/Observer/ObserverExample.cs) |
| State | Behavioral | Delegates order operations to objects that encode the current lifecycle state. | 🔴 Advanced | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/State/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/State/StateExample.cs) |
| Strategy | Behavioral | Switches how payment fees are calculated while keeping checkout the same. | 🟢 Beginner | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/StrategyExample.cs) |
| Template Method | Behavioral | Keeps document processing in a fixed order while subclasses supply a format-specific step. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/TemplateMethodExample.cs) |
| Visitor | Behavioral | Adds cart calculations through double dispatch across distinct item types. | 🔴 Advanced | [Guide](../src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Behavioral/Visitor/VisitorExample.cs) |

## Modern design patterns

| Pattern | Category | Description | Difficulty | Documentation | Source |
| --- | --- | --- | --- | --- | --- |
| Simple Factory | Application & Data | Chooses a receipt formatter in one place. | 🟢 Beginner | [Guide](../src/DesignPatterns.Console/Patterns/Application/SimpleFactory/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Application/SimpleFactory/SimpleFactoryExample.cs) |
| Result | Application & Data | Reports accepted orders and typed business rejections. | 🟢 Beginner | [Guide](../src/DesignPatterns.Console/Patterns/Application/Result/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Application/Result/ResultExample.cs) |
| Repository | Application & Data | Keeps order dispatch separate from storage. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Application/Repository/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Application/Repository/RepositoryExample.cs) |
| Unit of Work | Application & Data | Commits orders and their stock changes together. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Application/UnitOfWork/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Application/UnitOfWork/UnitOfWorkExample.cs) |
| Specification | Application & Data | Combines reusable rules for selecting orders. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Application/Specification/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Application/Specification/SpecificationExample.cs) |
| CQRS | Application & Data | Separates commands that write from queries that project a read view. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Application/CQRS/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Application/CQRS/CQRSExample.cs) |
| Cache-Aside | Application & Data | Loads missing prices and invalidates cached entries after an update. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Application/CacheAside/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Application/CacheAside/CacheAsideExample.cs) |
| Retry | Resilience | Repeats a scripted transient failure within an attempt limit. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Resilience/Retry/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Resilience/Retry/RetryExample.cs) |
| Circuit Breaker | Resilience | Pauses failing calls and tests recovery with one probe. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Resilience/CircuitBreaker/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Resilience/CircuitBreaker/CircuitBreakerExample.cs) |
| Publisher-Subscriber | Integration | Routes events by topic through an in-memory broker. | 🟡 Intermediate | [Guide](../src/DesignPatterns.Console/Patterns/Integration/PublisherSubscriber/README.md) | [Runner](../src/DesignPatterns.Console/Patterns/Integration/PublisherSubscriber/PublisherSubscriberExample.cs) |

See the [roadmap](ROADMAP.md#planned-examples) for the five planned examples.

Use the [comparison guide](PATTERN_COMPARISON.md) to choose between patterns with similar responsibilities.

[Repository home](../README.md) · [Learning guide](LEARNING_GUIDE.md) · [Pattern comparisons](PATTERN_COMPARISON.md) · [Documentation](README.md)
