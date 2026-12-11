# DesignPatterns

[![.NET 10 LTS](https://img.shields.io/badge/.NET-10%20LTS-512BD4)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
[![C#](https://img.shields.io/badge/C%23-14-239120)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![MIT license](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![CI](https://github.com/BugFactoryX/DesignPatterns/actions/workflows/ci.yml/badge.svg)](https://github.com/BugFactoryX/DesignPatterns/actions/workflows/ci.yml)

An interactive C# Design Patterns playground built with .NET 10 and Spectre.Console, featuring all 23 GoF patterns, practical examples, UML diagrams, unit tests, and comprehensive Markdown documentation.

- Browse by category, run an example, and read its guide from the terminal.
- Use the CLI to list patterns, run one by name, or run the entire catalog with a result summary.
- Compare patterns by intent and trade-offs, and follow each guide from the original problem to runnable C#.
- Run the examples locally with deterministic data and simulated integrations.

The application targets **.NET 10 LTS** and uses **C# 14** and **Spectre.Console**. The test project uses **xUnit**. The guides use **Markdown** and **Mermaid** and are readable on GitHub.

## Console preview

```text
DESIGN PATTERNS

C# / .NET 10 / Learning Playground

Select an option:
  Creational Patterns (5)
  Structural Patterns (7)
  Behavioral Patterns (11)
  All Design Patterns (23)
  Compare Patterns
  Run All Examples
  About
  Exit
```

## Quick start

Install the .NET 10 SDK, then run these commands from a terminal.

```bash
git clone https://github.com/BugFactoryX/DesignPatterns.git
cd DesignPatterns
dotnet restore DesignPatterns.slnx
dotnet run --project src/DesignPatterns.Console
```

```bash
dotnet run --project src/DesignPatterns.Console -- --list
dotnet run --project src/DesignPatterns.Console -- --run Strategy
dotnet run --project src/DesignPatterns.Console -- --run "Factory Method"
dotnet run --project src/DesignPatterns.Console -- --run-all
dotnet run --project src/DesignPatterns.Console -- --help
```

See [Getting Started](docs/GETTING_STARTED.md) for builds, CLI exit codes, and publishing.

## All 23 design patterns

**Beginner** examples have a small set of roles and a straightforward execution path. **Intermediate** examples follow several collaborators or a lifecycle rule. **Advanced** examples involve recursive evaluation, state encapsulation, or double dispatch.

### Creational

[Creational category guide](src/DesignPatterns.Console/Patterns/Creational/README.md)

| Pattern | Difficulty |
|---|---|
| [Abstract Factory](src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) | Intermediate |
| [Builder](src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) | Beginner |
| [Factory Method](src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) | Intermediate |
| [Prototype](src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md) | Beginner |
| [Singleton](src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md) | Intermediate |

### Structural

[Structural category guide](src/DesignPatterns.Console/Patterns/Structural/README.md)

| Pattern | Difficulty |
|---|---|
| [Adapter](src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) | Beginner |
| [Bridge](src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) | Intermediate |
| [Composite](src/DesignPatterns.Console/Patterns/Structural/Composite/README.md) | Intermediate |
| [Decorator](src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) | Beginner |
| [Facade](src/DesignPatterns.Console/Patterns/Structural/Facade/README.md) | Beginner |
| [Flyweight](src/DesignPatterns.Console/Patterns/Structural/Flyweight/README.md) | Intermediate |
| [Proxy](src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md) | Beginner |

### Behavioral

[Behavioral category guide](src/DesignPatterns.Console/Patterns/Behavioral/README.md)

| Pattern | Difficulty |
|---|---|
| [Chain of Responsibility](src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/README.md) | Intermediate |
| [Command](src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md) | Intermediate |
| [Interpreter](src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/README.md) | Advanced |
| [Iterator](src/DesignPatterns.Console/Patterns/Behavioral/Iterator/README.md) | Intermediate |
| [Mediator](src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md) | Intermediate |
| [Memento](src/DesignPatterns.Console/Patterns/Behavioral/Memento/README.md) | Advanced |
| [Observer](src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) | Intermediate |
| [State](src/DesignPatterns.Console/Patterns/Behavioral/State/README.md) | Advanced |
| [Strategy](src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) | Beginner |
| [Template Method](src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md) | Intermediate |
| [Visitor](src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md) | Advanced |

The [pattern index](docs/PATTERN_INDEX.md) includes descriptions and source links. The [comparison guide](docs/PATTERN_COMPARISON.md) covers commonly confused patterns.

## Architecture

```mermaid
flowchart LR
    Program --> ConsoleApplication
    ConsoleApplication --> PatternRegistry
    ConsoleApplication --> Presentation
    Presentation --> Console["Injected IAnsiConsole"]
    Presentation --> IPatternExample
    PatternRegistry --> IPatternExample
    IPatternExample --> Example["Pattern runner"]
    Example --> Domain["Pattern types"]
```

The menu and CLI share a registry and console. Each runner assembles a local example and sends its output to the line writer supplied by the renderer. The domain types stay independent of the console. [Architecture and project layout](docs/ARCHITECTURE.md)

## Testing

```bash
dotnet build DesignPatterns.slnx -c Release
dotnet test DesignPatterns.slnx -c Release --no-build
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run-all
```

CI restores the solution, builds Release, runs the test suite, and checks that every example completes. [CI workflow](.github/workflows/ci.yml)

## Documentation and contributing

- [Documentation guide](docs/README.md)
- [Pattern README template](docs/PATTERN_TEMPLATE.md)
- [Engineering guidelines](docs/engineering-guidelines.md)
- [Contributing guide](CONTRIBUTING.md)
- [Roadmap](docs/ROADMAP.md)

## Suggested GitHub topics

`csharp`, `dotnet`, `dotnet10`, `design-patterns`, `gof-patterns`, `spectre-console`, `software-architecture`, `education`, `learning`, `clean-code`, `solid-principles`, `console-application`

## License

Released under the [MIT License](LICENSE).
