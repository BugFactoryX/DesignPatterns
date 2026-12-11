<div align="center">
  <h1>Design Patterns in C#</h1>
  <p>Learn all 23 Gang of Four patterns by running small C# examples, tracing how their objects collaborate, and trying one change at a time.</p>
  <p>
    <a href="https://dotnet.microsoft.com/en-us/download/dotnet/10.0"><img alt=".NET 10 LTS" src="https://img.shields.io/badge/.NET-10%20LTS-512BD4"></a>
    <a href="https://learn.microsoft.com/en-us/dotnet/csharp/"><img alt="C# 14" src="https://img.shields.io/badge/C%23-14-239120"></a>
    <a href="https://www.nuget.org/packages/Spectre.Console"><img alt="Spectre.Console" src="https://img.shields.io/badge/Console-Spectre.Console-7C3AED"></a>
    <a href="LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/License-MIT-blue"></a>
    <a href="https://github.com/BugFactoryX/DesignPatterns/actions/workflows/ci.yml"><img alt="GitHub Actions CI" src="https://github.com/BugFactoryX/DesignPatterns/actions/workflows/ci.yml/badge.svg"></a>
    <a href="#design-patterns"><img alt="23 GoF patterns" src="https://img.shields.io/badge/GoF%20patterns-23-166534"></a>
    <a href="tests/README.md"><img alt="Unit tests use xUnit" src="https://img.shields.io/badge/Unit%20tests-xUnit-0369A1"></a>
  </p>
  <p>
    <a href="#about">About</a> ·
    <a href="#getting-started">Getting Started</a> ·
    <a href="#learning-path">Learning Path</a> ·
    <a href="#design-patterns">Design Patterns</a> ·
    <a href="#project-structure">Project Structure</a> ·
    <a href="#architecture">Architecture</a>
    <br>
    <a href="#console-application">Console Application</a> ·
    <a href="#testing">Testing</a> ·
    <a href="#documentation">Documentation</a> ·
    <a href="#contributing">Contributing</a> ·
    <a href="#roadmap">Roadmap</a>
  </p>
</div>

## About

A **design pattern** is a reusable way to organize code around a recurring design problem. Imagine a checkout that supports three payment methods. The *Strategy* pattern shows how to give each method its own calculation while keeping one checkout operation.

Patterns give developers a shared vocabulary and a place to start when construction becomes complicated, objects need to work together, or a program needs several interchangeable behaviors. The examples here start with a direct C# approach so you can see which change makes a pattern helpful.

The **Gang of Four** are Erich Gamma, Richard Helm, Ralph Johnson, and John Vlissides. Their book describes 23 classic patterns grouped into creational, structural, and behavioral categories. [Design Patterns: Elements of Reusable Object-Oriented Software](https://www.informit.com/store/design-patterns-elements-of-reusable-object-oriented-9780201633610)

Patterns are optional. A plain method, a constructor, or a short conditional often fits a small, stable problem. Introduce a pattern when you can identify the recurring change or coordination problem it solves.

### Project highlights

| Run the examples | Read the designs | Check your understanding |
|---|---|---|
| 23 self-contained examples across three categories. Interactive menu and CLI, verified on Windows and Linux. | A UML class diagram, source walkthrough, and recorded console output for each pattern. | Automated xUnit tests, a three-level learning path, and one practical exercise per lesson. |

## Getting Started

1. **Install the .NET 10 SDK** and Git. Open a terminal and check that `dotnet --version` reports a 10.0 SDK. [Download .NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
2. **Clone the repository.** This makes a local copy of the project.

   ```bash
   git clone https://github.com/BugFactoryX/DesignPatterns.git
   ```

3. **Open the project folder.** The remaining commands run beside `DesignPatterns.slnx`.

   ```bash
   cd DesignPatterns
   ```

4. **Restore packages.** This retrieves the dependencies declared by the application and test projects.

   ```bash
   dotnet restore DesignPatterns.slnx
   ```

5. **Build the solution.** This compiles both projects in Release.

   ```bash
   dotnet build DesignPatterns.slnx -c Release --no-restore
   ```

6. **Start the console.** Run it without application arguments to open the menu in an interactive terminal with ANSI support.

   ```bash
   dotnet run --project src/DesignPatterns.Console -c Release --no-build
   ```

7. **Choose a pattern.** Use the arrow keys and Enter to open **Creational Patterns**, choose **Builder**, and select **Run Example**.
8. **Read its lesson.** Choose **View Documentation** to print the Markdown guide. Use the [Builder lesson](src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) on GitHub to render its diagram and open its links.
9. **Run the tests.** Exit the menu and run the test suite against the Release build.

   ```bash
   dotnet test DesignPatterns.slnx -c Release --no-build
   ```

> [!TIP]
> Use `--list`, `--run Strategy`, or `--run-all` when a terminal cannot open the menu. [Copyable CLI commands and exit codes](docs/GETTING_STARTED.md#cli-mode)

## Learning Path

Start with the problems you can recognize in a small program. For each lesson, read the direct approach, predict what the example will print, run it, and try the exercise. [C# foundations used in the lessons](docs/LEARNING_GUIDE.md)

```mermaid
flowchart LR
    Foundations["1 · Foundations<br/>Build, copy, and wrap objects"]
    ObjectDesign["2 · Object-oriented design<br/>Create families and coordinate objects"]
    Advanced["3 · Advanced patterns<br/>Model state, expressions, and operations"]
    Foundations --> ObjectDesign --> Advanced
```

### Level 1 – Foundations

Read a simple C# class and call a method. Use the learning guide if constructors or interfaces are new. Build and copy objects, then learn to pass, translate, replace, and wrap a dependency.

[Builder](src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) → [Prototype](src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md) → [Facade](src/DesignPatterns.Console/Patterns/Structural/Facade/README.md) → [Adapter](src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) → [Strategy](src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) → [Decorator](src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) → [Proxy](src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md)

### Level 2 – Object-Oriented Design

Finish Level 1. You should be able to explain why an interface lets a caller use different objects. Use the same contracts to create families, build trees, share objects, control traversal, and coordinate several participants.

[Factory Method](src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) → [Abstract Factory](src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) → [Singleton](src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md) → [Composite](src/DesignPatterns.Console/Patterns/Structural/Composite/README.md) → [Bridge](src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) → [Flyweight](src/DesignPatterns.Console/Patterns/Structural/Flyweight/README.md) → [Iterator](src/DesignPatterns.Console/Patterns/Behavioral/Iterator/README.md) → [Template Method](src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md) → [Command](src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md) → [Chain of Responsibility](src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/README.md) → [Observer](src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) → [Mediator](src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md)

### Level 3 – Advanced Design Patterns

Work through Strategy, Composite, Command, and Iterator first. Be comfortable following a method call from one object to another. Build on delegation and composition to model transitions, restore private state, evaluate expression trees, and add operations across item types.

[State](src/DesignPatterns.Console/Patterns/Behavioral/State/README.md) → [Memento](src/DesignPatterns.Console/Patterns/Behavioral/Memento/README.md) → [Interpreter](src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/README.md) → [Visitor](src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md)

## Design Patterns

Pick the kind of problem you are solving. The lesson gives you the full walkthrough, the example link takes you to the runnable command, and the source link opens the C# runner.

### Creational patterns

Creational patterns organize how objects are made. They help when constructing related objects, choosing an implementation, or managing copies and shared identity. Think of ordering a coordinated kitchen set or configuring a laptop from options. Start here when creation rules dominate a caller’s code.

**5 examples** · [Category guide](src/DesignPatterns.Console/Patterns/Creational/README.md)

| Pattern | What it solves | Difficulty | Example | Documentation | Source |
| --- | --- | --- | --- | --- | --- |
| Abstract Factory | Creates related products through a family-specific factory. | 🟡 Intermediate | [Cross-platform settings screen](src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/AbstractFactoryExample.cs) |
| Builder | Assembles a configurable computer through named construction steps. | 🟢 Beginner | [Computer configuration](src/DesignPatterns.Console/Patterns/Creational/Builder/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Creational/Builder/BuilderExample.cs) |
| Factory Method | Lets creator subclasses choose the product used by a shared workflow. | 🟡 Intermediate | [Notification delivery](src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/FactoryMethodExample.cs) |
| Prototype | Creates a new document by copying an existing document and its paragraphs. | 🟢 Beginner | [Document cloning](src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Creational/Prototype/PrototypeExample.cs) |
| Singleton | Provides one lazily initialized, thread-safe application configuration. | 🟡 Intermediate | [Shared application configuration](src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Creational/Singleton/SingletonExample.cs) |

### Structural patterns

Structural patterns organize how objects fit together. They help when an existing object needs a compatible interface, a wrapper, or a place in a group. Think of placing a travel adapter between a plug and an outlet. Start here when the pieces already exist and their connection needs to change.

**7 examples** · [Category guide](src/DesignPatterns.Console/Patterns/Structural/README.md)

| Pattern | What it solves | Difficulty | Example | Documentation | Source |
| --- | --- | --- | --- | --- | --- |
| Adapter | Translates a payment contract into the interface of a legacy provider. | 🟢 Beginner | [Legacy payment provider integration](src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Structural/Adapter/AdapterExample.cs) |
| Bridge | Lets remote controls and devices vary independently through a shared device contract. | 🟡 Intermediate | [Remote controls for a television and a radio](src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Structural/Bridge/BridgeExample.cs) |
| Composite | Treats files and directories uniformly in a recursive hierarchy. | 🟡 Intermediate | [File and directory sizes](src/DesignPatterns.Console/Patterns/Structural/Composite/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Structural/Composite/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Structural/Composite/CompositeExample.cs) |
| Decorator | Adds coffee options by wrapping a drink through the same component interface. | 🟢 Beginner | [Coffee customization](src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Structural/Decorator/DecoratorExample.cs) |
| Facade | Coordinates home theater devices through a small task-oriented interface. | 🟢 Beginner | [Starting and stopping a home theater](src/DesignPatterns.Console/Patterns/Structural/Facade/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Structural/Facade/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Structural/Facade/FacadeExample.cs) |
| Flyweight | Shares immutable tree types while each tree stores its own position. | 🟡 Intermediate | [Shared tree types in a forest](src/DesignPatterns.Console/Patterns/Structural/Flyweight/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Structural/Flyweight/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Structural/Flyweight/FlyweightExample.cs) |
| Proxy | Uses an image stand-in to defer loading until the first display. | 🟢 Beginner | [Lazy-loaded image](src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Structural/Proxy/ProxyExample.cs) |

### Behavioral patterns

Behavioral patterns organize how objects share work and decisions. They help when responsibility, state, or the choice of operation changes. Think of a service desk forwarding a question or sending an update to subscribers. Start here when the difficulty is deciding who should act and in what order.

**11 examples** · [Category guide](src/DesignPatterns.Console/Patterns/Behavioral/README.md)

| Pattern | What it solves | Difficulty | Example | Documentation | Source |
| --- | --- | --- | --- | --- | --- |
| Chain of Responsibility | Passes an approval request along linked handlers until one can decide. | 🟡 Intermediate | [Expense approvals](src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/ChainOfResponsibilityExample.cs) |
| Command | Represents editor actions as objects that can be executed and undone. | 🟡 Intermediate | [Undoable text edits](src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/Command/CommandExample.cs) |
| Interpreter | Evaluates arithmetic expressions by giving each syntax node its own rules. | 🔴 Advanced | [Simple mathematical expressions](src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/InterpreterExample.cs) |
| Iterator | Traverses a playlist through independent cursors that hide the underlying collection. | 🟡 Intermediate | [Custom playlist traversal](src/DesignPatterns.Console/Patterns/Behavioral/Iterator/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/Iterator/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/Iterator/IteratorExample.cs) |
| Mediator | Routes messages through a chat room so participants can communicate without peer dependencies. | 🟡 Intermediate | [Chat room communication](src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/Mediator/MediatorExample.cs) |
| Memento | Captures editor state as an opaque snapshot that can be restored later. | 🔴 Advanced | [Editor state restoration](src/DesignPatterns.Console/Patterns/Behavioral/Memento/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/Memento/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/Memento/MementoExample.cs) |
| Observer | Notifies subscribed displays when a stock price changes. | 🟡 Intermediate | [Stock price notifications](src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/Observer/ObserverExample.cs) |
| State | Delegates order operations to objects that encode the current lifecycle state. | 🔴 Advanced | [Order lifecycle](src/DesignPatterns.Console/Patterns/Behavioral/State/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/State/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/State/StateExample.cs) |
| Strategy | Switches how payment fees are calculated while keeping checkout the same. | 🟢 Beginner | [Payment processing](src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/Strategy/StrategyExample.cs) |
| Template Method | Keeps document processing in a fixed order while subclasses supply a format-specific step. | 🟡 Intermediate | [Document processing workflow](src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/TemplateMethodExample.cs) |
| Visitor | Adds cart calculations through double dispatch across distinct item types. | 🔴 Advanced | [Shopping cart calculations](src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md#step-by-step-execution) | [Lesson](src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md) | [C# runner](src/DesignPatterns.Console/Patterns/Behavioral/Visitor/VisitorExample.cs) |

## Project Structure

The main folders are shown below. The category guides link each of the 23 lesson folders.

```text
.
├── .github/
│   ├── README.md
│   ├── copilot-instructions.md
│   └── workflows/
│       ├── README.md
│       └── ci.yml
├── docs/
│   ├── README.md
│   └── assets/console/
├── src/
│   ├── README.md
│   └── DesignPatterns.Console/
│       ├── Program.cs
│       ├── Common/
│       ├── Presentation/
│       └── Patterns/
│           ├── Creational/
│           ├── Structural/
│           └── Behavioral/
├── tests/
│   ├── README.md
│   └── DesignPatterns.Tests/
│       ├── Common/
│       ├── Creational/
│       ├── Structural/
│       └── Behavioral/
├── AGENTS.md
├── CONTRIBUTING.md
├── DesignPatterns.slnx
├── Directory.Build.props
├── global.json
├── LICENSE
└── README.md
```

| Folder | Responsibility | What you will find here | Documentation |
|---|---|---|---|
| `src/` | Application source | The console project and its executable entry point | [Source guide](src/README.md) |
| `src/DesignPatterns.Console/` | Application host | Startup, catalog, presentation, and pattern examples | [Console project](src/DesignPatterns.Console/README.md) |
| `Common/` | Shared example contracts | Registry, runner interface, and category enum | [Common](src/DesignPatterns.Console/Common/README.md) |
| `Presentation/` | Terminal interactions | Menus, CLI routing, execution results, and output formatting | [Presentation](src/DesignPatterns.Console/Presentation/README.md) |
| `Patterns/` | Independent demonstrations | 23 implementations, runners, and lessons | [Patterns](src/DesignPatterns.Console/Patterns/README.md) |
| `Creational/` | Object creation | Builders, factories, copying, and shared identity | [Creational](src/DesignPatterns.Console/Patterns/Creational/README.md) |
| `Structural/` | Object composition | Wrappers, reusable parts, and object trees | [Structural](src/DesignPatterns.Console/Patterns/Structural/README.md) |
| `Behavioral/` | Object collaboration | Algorithms, requests, subscriptions, and transitions | [Behavioral](src/DesignPatterns.Console/Patterns/Behavioral/README.md) |
| `tests/` | Automated verification | The xUnit project, category fixtures, and shared console checks | [Tests](tests/README.md) |
| `docs/` | Shared learning material | Setup, C# concepts, architecture, comparisons, and terminal captures | [Documentation](docs/README.md) |
| `.github/` | GitHub repository support | Contributor instruction entry point and workflow definitions | [GitHub configuration guide](.github/README.md) |
| `.github/workflows/` | Continuous integration | Ubuntu restore, build, unit tests, and smoke test | [Workflows](.github/workflows/README.md) |

## Architecture

```mermaid
flowchart TD
    Program["Program.cs"] --> App["ConsoleApplication"]
    Program --> Registry["PatternRegistry"]
    App --> Menu["MainMenu and PatternMenu"]
    App --> CLI["CLI commands"]
    Registry --> Menu
    Registry --> CLI
    Menu --> Renderer["PatternRenderer"]
    CLI --> Renderer
    Renderer --> Runner["Selected IPatternExample"]
    Runner --> Domain["Local pattern implementation"]
    Runner -->|Plain-text output| Renderer
    Renderer --> Console["Supplied Spectre.Console"]
```

Select **Run Example** from a pattern menu, or pass its name to `--run`. Both routes use the same registry. The renderer calls the selected runner, which creates the example objects and calls them in order. The runner sends its observations back through a line writer, and the renderer displays them with the execution result. [Architecture walkthrough](docs/ARCHITECTURE.md)

## Console Application

The captures below show the running application. Category choices explain what each group teaches. Guides and comparisons keep their Markdown text, with headings emphasized. Open the linked lesson on GitHub to see rendered diagrams and follow its links.

### Main menu

![Main menu with the three categories, complete catalog, comparison guide, and Run All Examples](docs/assets/console/main-menu.png)

<details>
<summary>Category and pattern menus</summary>

The Behavioral category shows what its examples teach and adds short scenario hints when they fit. Picking Strategy opens a view with its difficulty, learning goal, and example before you choose what to do next.

![Behavioral category with Chain of Responsibility, Observer, Strategy, and other examples](docs/assets/console/category-menu.png)

![Strategy pattern menu showing Run Example and View Documentation](docs/assets/console/pattern-menu.png)

</details>

<details>
<summary>Example execution</summary>

Strategy runs the same simulated payment through three algorithms. The fee and total change with the selected implementation.

![Strategy console output showing card, PayPal, and bank transfer receipts](docs/assets/console/example-execution.png)

</details>

<details>
<summary>Documentation and pattern comparison</summary>

**View Documentation** opens the selected lesson. **Compare Patterns** opens the shared comparison guide from the main menu.

![Strategy Markdown lesson printed in the console](docs/assets/console/documentation-view.png)

![Pattern comparison guide printed in the console](docs/assets/console/pattern-comparison.png)

</details>

<details>
<summary>Run All Examples and execution summary</summary>

The complete run attempts all registered examples and reports category counts and overall totals. When an example fails, the run shows the reason and the summary names the failed examples.

![Interactive run-all result with 5 creational, 7 structural, and 11 behavioral passes](docs/assets/console/run-all-summary.png)

</details>

## Testing

The xUnit project covers pattern behavior, catalog lookups, CLI output, and menu navigation. Each lesson points to the fixture that checks its behavior. CI restores the solution, builds Release, runs the test suite, and smoke-tests the complete catalog. [Test project guide](tests/DesignPatterns.Tests/README.md) · [Run the tests](docs/GETTING_STARTED.md#run-the-tests) · [CI workflow](.github/workflows/ci.yml)

## Documentation

| If you want to… | Read |
|---|---|
| Install the SDK, use the console, or publish a local build | [Getting Started](docs/GETTING_STARTED.md) |
| Review C# and object-oriented design concepts before a lesson | [Learning Guide](docs/LEARNING_GUIDE.md) |
| Find any of the 23 lessons and its runner | [Pattern Index](docs/PATTERN_INDEX.md) |
| Choose between patterns with similar structures | [Pattern Comparison](docs/PATTERN_COMPARISON.md) |
| Find the rest of the repository guides | [Documentation index](docs/README.md) |

## Contributing

Start with the relevant folder guide and the lesson you plan to change. Check the actual code and console output, preserve the previous and next links, and follow the verification steps for your change. [Contributing guide](CONTRIBUTING.md) · [Pattern lesson template](docs/PATTERN_TEMPLATE.md) · [Engineering guidelines](docs/engineering-guidelines.md)

## Roadmap

The current learning path covers the 23 classic GoF patterns. The roadmap records later architectural, integration, and resilience topics. [Roadmap](docs/ROADMAP.md)

## License

Released under the [MIT License](LICENSE).
