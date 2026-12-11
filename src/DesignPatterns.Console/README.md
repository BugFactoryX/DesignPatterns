# Console application

This project runs the 23 GoF examples. [Program.cs](Program.cs) assembles the catalog and hands the arguments to the application.

| Folder | Responsibility |
|---|---|
| [Common](Common/README.md) | Defines the runner contract, categories, and explicit registry. |
| [Presentation](Presentation/README.md) | Dispatches commands, runs menus, and formats results and guides. |
| [Patterns](Patterns/README.md) | Contains the independently runnable examples and their C# domain types. |

Presentation consumes the registry and runs examples through their shared contract. Runners assemble their own domain objects. Keep the project boundaries and packaging conventions in the [architecture guide](../../docs/ARCHITECTURE.md) and [console instructions](AGENTS.md) when extending the app.
