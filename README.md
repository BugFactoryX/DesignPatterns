<p align="center">
  <img src="docs/assets/design-patterns-banner.svg" width="900" alt="Design Patterns in C# banner showing classic and modern pattern branches">
</p>

<h1 align="center">Design Patterns in C#</h1>

<p align="center">
  Run 38 C# design pattern examples in an offline .NET 10 console app, including all 23 <strong>Gang of Four patterns</strong> and 15 modern patterns.
  If you know basic C#, start with Builder to see how a pattern solves a problem in working code.
</p>

<p align="center">
  <a href="https://dotnet.microsoft.com/en-us/download/dotnet/10.0"><img alt=".NET 10 SDK" src="https://img.shields.io/badge/.NET-10-512BD4"></a>
  <a href="https://www.nuget.org/packages/Spectre.Console"><img alt="Spectre.Console" src="https://img.shields.io/badge/Console-Spectre.Console-067A72"></a>
  <a href="https://github.com/BugFactoryX/DesignPatterns/actions/workflows/ci.yml?query=branch%3Amain"><img alt="GitHub Actions CI on main" src="https://github.com/BugFactoryX/DesignPatterns/actions/workflows/ci.yml/badge.svg?branch=main"></a>
  <a href="LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/License-MIT-blue"></a>
</p>

<p align="center">
  <a href="#getting-started">Quick start</a> ·
  <a href="#design-patterns">Pattern catalog</a> ·
  <a href="#learning-path">Learning path</a> ·
  <a href="#documentation">Documentation</a>
</p>

## Console application

Choose a pattern, run its example, and open the lesson when you want to follow the calls through the C# source.

![Main menu with six categories grouped under Classic Design Patterns and Modern Design Patterns](docs/assets/console/main-menu.png)

<details>
<summary>See the other console views</summary>

**Browse and choose.** The Resilience menu lists four examples and their scenarios. Open Timeout to see its difficulty, learning goal, and actions.

![Resilience category with Retry, Circuit Breaker, Timeout, and Bulkhead](docs/assets/console/category-menu.png)

![Timeout menu showing its difficulty, Run Example, and View Documentation](docs/assets/console/pattern-menu.png)

**Run and read.** Timeout uses a controlled clock to show a late shipping quote and caller cancellation. The console prints the guides with highlighted headings. The GitHub guides include clickable links and rendered diagrams.

![Timeout console output showing an on-time quote, a late result, and caller cancellation](docs/assets/console/example-execution.png)

![Timeout Markdown lesson printed in the console](docs/assets/console/documentation-view.png)

![Pattern comparison guide printed in the console](docs/assets/console/pattern-comparison.png)

**Check the whole catalog.** The summary counts successes and failures by category and names failed examples.

![Interactive run-all result with 38 passes across six categories](docs/assets/console/run-all-summary.png)

</details>

## Getting started

Install [Git](https://git-scm.com/downloads) and the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Run these commands in a terminal.

```bash
git clone --branch main https://github.com/BugFactoryX/DesignPatterns.git
cd DesignPatterns
dotnet run --project src/DesignPatterns.Console -c Release
```

Select **Creational Patterns**, choose **Builder**, and select **Run Example**. If your terminal cannot open the menu, run Builder directly after the build.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Builder
```

The [setup guide](docs/GETTING_STARTED.md) lists the CLI commands, exit codes, and publish steps.

## Design patterns

Each lesson includes the problem, a direct solution, the C# implementation, a Mermaid diagram, and an exercise. The [full index](docs/PATTERN_INDEX.md) includes difficulty and runner links.

### Classic patterns

#### Creational patterns

Choose how objects are made.

| Pattern | Example |
| --- | --- |
| [Abstract Factory](src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) | Create matching controls for a settings screen |
| [Builder](src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) | Configure a computer one part at a time |
| [Factory Method](src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) | Choose email or SMS within a shared sending workflow |
| [Prototype](src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md) | Clone a document and edit each copy independently |
| [Singleton](src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md) | Share one immutable configuration instance |

#### Structural patterns

Fit existing objects together.

| Pattern | Example |
| --- | --- |
| [Adapter](src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) | Translate euro amounts for a provider that expects cents |
| [Bridge](src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) | Use the same remote design with a television or radio |
| [Composite](src/DesignPatterns.Console/Patterns/Structural/Composite/README.md) | Add up the sizes of files and nested directories |
| [Decorator](src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) | Add milk and syrup to a coffee order |
| [Facade](src/DesignPatterns.Console/Patterns/Structural/Facade/README.md) | Start a movie with one call |
| [Flyweight](src/DesignPatterns.Console/Patterns/Structural/Flyweight/README.md) | Share tree type data across many positions |
| [Proxy](src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md) | Load an image when it is first displayed |

#### Behavioral patterns

Decide how objects share work.

| Pattern | Example |
| --- | --- |
| [Chain of Responsibility](src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/README.md) | Pass an expense request to someone who can approve it |
| [Command](src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md) | Record and undo text edits |
| [Interpreter](src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/README.md) | Evaluate an arithmetic expression tree |
| [Iterator](src/DesignPatterns.Console/Patterns/Behavioral/Iterator/README.md) | Walk a playlist in order with independent cursors |
| [Mediator](src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md) | Route messages through a chat room |
| [Memento](src/DesignPatterns.Console/Patterns/Behavioral/Memento/README.md) | Restore an editor's text and cursor |
| [Observer](src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) | Notify stock displays when the price changes |
| [State](src/DesignPatterns.Console/Patterns/Behavioral/State/README.md) | Allow order actions according to its current status |
| [Strategy](src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) | Switch payment fee calculations within one checkout |
| [Template Method](src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md) | Share a document workflow across text formats |
| [Visitor](src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md) | Apply price and fulfillment calculations to cart items |

### Modern patterns

Each example is a deterministic simulation using local data.

#### Application & Data

| Pattern | Example |
| --- | --- |
| [Simple Factory](src/DesignPatterns.Console/Patterns/Application/SimpleFactory/README.md) | Choose a receipt formatter |
| [Result](src/DesignPatterns.Console/Patterns/Application/Result/README.md) | Explain why an order was accepted or rejected |
| [Repository](src/DesignPatterns.Console/Patterns/Application/Repository/README.md) | Mark an order ready through a storage contract |
| [Unit of Work](src/DesignPatterns.Console/Patterns/Application/UnitOfWork/README.md) | Commit orders and stock changes together |
| [Specification](src/DesignPatterns.Console/Patterns/Application/Specification/README.md) | Combine eligibility rules for shipments |
| [CQRS](src/DesignPatterns.Console/Patterns/Application/CQRS/README.md) | Record a shipment and read a simpler tracking view |
| [Cache-Aside](src/DesignPatterns.Console/Patterns/Application/CacheAside/README.md) | Cache product prices and invalidate them on updates |

#### Resilience

| Pattern | Example |
| --- | --- |
| [Retry](src/DesignPatterns.Console/Patterns/Resilience/Retry/README.md) | Recover a transiently failing stock lookup |
| [Circuit Breaker](src/DesignPatterns.Console/Patterns/Resilience/CircuitBreaker/README.md) | Pause failing quotes and run a recovery probe |
| [Timeout](src/DesignPatterns.Console/Patterns/Resilience/Timeout/README.md) | Stop waiting for a late shipping quote |
| [Bulkhead](src/DesignPatterns.Console/Patterns/Resilience/Bulkhead/README.md) | Keep billing available when inventory is at capacity |

#### Integration

| Pattern | Example |
| --- | --- |
| [Publisher-Subscriber](src/DesignPatterns.Console/Patterns/Integration/PublisherSubscriber/README.md) | Send shipment and inventory messages by topic |
| [Transactional Outbox](src/DesignPatterns.Console/Patterns/Integration/TransactionalOutbox/README.md) | Save an order and record its event in one commit |
| [Transactional Inbox](src/DesignPatterns.Console/Patterns/Integration/TransactionalInbox/README.md) | Apply a repeated fulfillment message once |
| [Saga](src/DesignPatterns.Console/Patterns/Integration/Saga/README.md) | Coordinate checkout and compensate after a failed step |

## Learning path

1. **Start with one change.** Build a computer, wrap an espresso, or change a payment strategy.
2. **Follow several collaborators.** Trace a factory, walk a directory tree, or follow a stock notification.
3. **Choose by trade-off.** Compare how State, Memento, and Visitor handle change. Explain when the direct solution would be enough.

```mermaid
flowchart LR
    Run["Run one example"] --> Read["Trace the calls"]
    Read --> Change["Try the exercise"]
    Change --> Check["Check the result and tests"]
```

The [learning guide](docs/LEARNING_GUIDE.md#suggested-lesson-order) gives the full classic lesson order. Continue with the [modern lessons](docs/LEARNING_GUIDE.md#modern-lesson-order) for application boundaries, failure handling, and messaging.

## Project structure

| Area | Start here |
| --- | --- |
| `src/DesignPatterns.Console/` | [Console project](src/DesignPatterns.Console/README.md) and [pattern folders](src/DesignPatterns.Console/Patterns/README.md) |
| `tests/DesignPatterns.Tests/` | [xUnit fixtures](tests/DesignPatterns.Tests/README.md) for patterns, menus, and CLI |
| `docs/` | [Learning material and engineering guides](docs/README.md) |
| `.github/` | [GitHub guide](.github/GITHUB_GUIDE.md) and [CI workflow](.github/workflows/ci.yml) |

### Architecture

```mermaid
flowchart LR
    Start["Program.cs"] --> App["Console application"]
    Start --> Catalog["Pattern registry"]
    App --> Catalog
    App -->|run or browse| View["Console presentation"]
    Catalog --> Demo["Pattern runners"]
    View --> Demo
    Demo --> Code["Pattern roles"]
    View --> Guides["Packaged guides"]
```

Read the [architecture guide](docs/ARCHITECTURE.md) for dependency boundaries and the path from a CLI command to a pattern.

## Testing

The xUnit project groups pattern behavior tests by their six categories. Dedicated [catalog fixtures](tests/DesignPatterns.Tests/Common/README.md) and [presentation fixtures](tests/DesignPatterns.Tests/Presentation/README.md) check registration, CLI results, packaged lessons, and menu navigation. CI runs the same solution and exercises the full console catalog.

```bash
dotnet test DesignPatterns.slnx -c Release
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run-all
```

See the [fixtures](tests/DesignPatterns.Tests/README.md) and [verification commands](CONTRIBUTING.md#verification).

## Documentation

- [Getting started](docs/GETTING_STARTED.md) for terminal setup, CLI flags, and publishing.
- [Learning guide](docs/LEARNING_GUIDE.md) for C# concepts and the order of lessons.
- [Pattern index](docs/PATTERN_INDEX.md) for all 38 runnable examples and their lessons.
- [Pattern comparisons](docs/PATTERN_COMPARISON.md) for designs that look alike or solve related problems.

## Related Projects

- [ArchitecturePatterns](https://github.com/BugFactoryX/ArchitecturePatterns) — Explore how design principles and patterns scale to runnable Layered, Clean, Onion, Hexagonal, Vertical Slice, Modular Monolith and Event-Driven architectures.

## Roadmap

The [roadmap](docs/ROADMAP.md) records both completed modern batches and the shape of the final catalog.

## Contributing

Choose the lesson or component you want to improve. Run its example, check its tests, and keep the guide aligned with the result. [Contributing guide](CONTRIBUTING.md) · [Engineering guidelines](docs/engineering-guidelines.md)

## License

[MIT License](LICENSE)
