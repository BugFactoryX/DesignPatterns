# Console application

Run 38 design patterns across six categories in this Spectre.Console application. Explore 23 classic Gang of Four patterns and 15 modern patterns through the interactive menu or CLI. Each example has a lesson that walks through the design, source code, and output.

| Start with | What it connects |
| --- | --- |
| [Program.cs](Program.cs) | Creates the registry, supplies the console, and returns the application's exit code. |
| [Presentation](Presentation/README.md) | Routes commands and menu choices, renders results, and opens packaged lessons. |
| [Common](Common/README.md) | Defines the runner contract and the catalog used by both entry routes. |
| [Patterns](Patterns/README.md) | Holds each runner, its pattern roles, and the lesson that explains its output. |
| [DesignPatterns.Console.csproj](DesignPatterns.Console.csproj) | Builds the executable and places the category guides, pattern lessons, and comparison guide in the output. |
| [GlobalUsings.cs](GlobalUsings.cs) | Owns the project-wide imports for the entry point, registry, examples, and presentation. |

Follow [Program.cs](Program.cs) into [ConsoleApplication.cs](Presentation/ConsoleApplication.cs). Then find [StrategyExample.cs](Patterns/Behavioral/Strategy/StrategyExample.cs) in the registry and trace how it calls the payment strategies.

[Source guide](../README.md) · [Startup walkthrough](../../docs/ARCHITECTURE.md#startup-and-execution) · [First run](../../docs/GETTING_STARTED.md)
