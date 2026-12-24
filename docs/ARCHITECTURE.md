# Architecture

The solution contains one executable and one test project. The project reference points from the tests to the executable. Pattern types are grouped by category and example, and operate independently of the presentation code.

## Project layout

The executable owns startup, presentation, and examples. The test project references the executable and mirrors its functional responsibilities. The original GoF examples stay in Creational, Structural, and Behavioral. The modern examples live in Application, Resilience, and Integration alongside their local domain types. [Project structure](../README.md#project-structure)

```text
src/DesignPatterns.Console/
├── Program.cs
├── Common/                 Catalog and runner contracts
├── Presentation/           CLI, menus and rendering
└── Patterns/
    └── <Category>/<Pattern>/   Runner, pattern types and lesson

tests/DesignPatterns.Tests/
├── Common/                 Catalog fixtures
├── Presentation/           CLI, menu and runner integration fixtures
└── <Category>/             Pattern-specific behavior fixtures
```

## Startup and execution

```mermaid
flowchart TD
    Program["Program.cs"] --> Registry["PatternRegistry"]
    Program --> Application["ConsoleApplication.RunAsync"]
    Program --> Console["IAnsiConsole"]
    Registry --> Example["IPatternExample catalog"]
    Application --> Mode{"Arguments present?"}
    Mode -->|No| Terminal{"Interactive terminal with ANSI support?"}
    Terminal -->|Yes| Main["MainMenu"]
    Terminal -->|No| Error["Diagnostic and exit code 2"]
    Mode -->|Yes| CLI["CLI dispatch"]
    Main --> Browse["PatternMenu"]
    Main --> Renderer["PatternRenderer"]
    Browse --> Renderer
    CLI -->|List or run| Renderer
    Application --> Console
    Renderer --> Console
    Renderer -->|Await with a line writer and caller token| Example
    Renderer --> Docs["Markdown in application output"]
    Example --> Domain["Local pattern types"]
```

1. The entry point creates the registry, supplies the default Spectre.Console instance to the application, and returns the application's exit code. [Program.cs](../src/DesignPatterns.Console/Program.cs)
2. With no arguments, the application opens the menu if the terminal is interactive and supports ANSI. If either capability is unavailable, the application prints a diagnostic and returns exit code `2`. When arguments are present, it dispatches the requested CLI operation. [ConsoleApplication](../src/DesignPatterns.Console/Presentation/ConsoleApplication.cs)
3. [MainMenu](../src/DesignPatterns.Console/Presentation/MainMenu.cs) groups the registered categories under **Classic Design Patterns** and **Modern Design Patterns** and calculates the counts from the registry. [PatternMenu](../src/DesignPatterns.Console/Presentation/PatternMenu.cs) uses typed choices to run examples, show packaged guides, and return to the parent or main menu.
4. The renderer writes the scenario and outcome to the supplied console and passes the runner a line writer for that same console. It reports execution failures, includes every outcome in the run-all summary, and resolves documentation paths from the application's output directory. [PatternRenderer](../src/DesignPatterns.Console/Presentation/PatternRenderer.cs)

## Registry and dependencies

The registry constructs one runner per pattern explicitly. Its read-only list is the order for browsing and run-all. It filters by category and searches display names case-insensitively. It rejects null entries, duplicate names and undefined categories during construction. The menu and CLI share the same registry instance. [PatternRegistry](../src/DesignPatterns.Console/Common/PatternRegistry.cs)

Each runner provides scenario metadata, assembles new objects for the demonstration, and writes plain-text lines through the supplied `Action<string>` delegate. The renderer awaits `RunAsync` and passes the caller's token through menus, guide reads, and example execution. Timeout and Bulkhead await the work they coordinate. Synchronous examples use the same contract through a default implementation that checks cancellation before calling their existing `Run`. The top-level CLI relies on normal terminal process interruption. [IPatternExample](../src/DesignPatterns.Console/Common/IPatternExample.cs) · [ISynchronousPatternExample](../src/DesignPatterns.Console/Common/ISynchronousPatternExample.cs)

The entry point and presentation own the Spectre.Console dependency. The 38 lessons each assemble their own collaborators. Application and integration lessons demonstrate persistence, messaging, and compensation using local objects and in-memory state. The executable runs offline. [Console project](../src/DesignPatterns.Console/DesignPatterns.Console.csproj) · [Integration patterns](../src/DesignPatterns.Console/Patterns/Integration/README.md)

The [project file](../src/DesignPatterns.Console/DesignPatterns.Console.csproj) copies guides into both build and publish output. The renderer forms the folder name with invariant title casing and removes spaces and hyphens. Chain of Responsibility uses `ChainOfResponsibility`, Cache-Aside uses `CacheAside`, and CQRS retains its uppercase name. The resolved name must identify a single portable folder. The renderer uses the category and application output directory to find that guide, and reads the shared comparisons from `Docs/PATTERN_COMPARISON.md`.

The pattern menu reads the difficulty from the packaged lesson when it is available. The renderer prints the complete Markdown text with emphasized headings. Use GitHub to render diagrams and follow links. The tests compare the documented output with the runner's actual output.

[global.json](../global.json) selects the SDK. [Directory.Build.props](../Directory.Build.props) owns the target framework, nullable context, and implicit-import setting. Each project declares its pinned packages and imports. [Console project and imports](../src/DesignPatterns.Console/README.md) · [xUnit project](../tests/DesignPatterns.Tests/DesignPatterns.Tests.csproj) · [Test imports](../tests/DesignPatterns.Tests/GlobalUsings.cs)

## Add or change a pattern

1. Keep the runner responsible for assembling the demonstration and reporting its results through the supplied line writer. Place it beside its domain types in the appropriate category. [Pattern categories](../src/DesignPatterns.Console/Patterns/README.md)
2. Register the runner in [PatternRegistry](../src/DesignPatterns.Console/Common/PatternRegistry.cs) and keep the folder, namespace, and guide paths aligned with the PascalCase name.
3. Write the [pattern guide](PATTERN_TEMPLATE.md) from verified behavior. Update the category guide and [index](PATTERN_INDEX.md).
4. Add [unit tests](../tests/DesignPatterns.Tests/README.md) for the defining pattern behavior and relevant invalid operations. Check build output, the CLI run, and the guide links.

[Repository home](../README.md) · [Console project](../src/DesignPatterns.Console/README.md) · [Documentation](README.md)
