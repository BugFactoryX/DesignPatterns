# Getting Started

## Prerequisites

Use the .NET 10 SDK and a terminal on Windows, Linux, or macOS. Interactive mode needs ANSI support and uses the terminal's arrow keys and Enter. Use the CLI switches in CI or when redirecting standard input. [Download .NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```bash
dotnet --info
```

The SDK selection in [global.json](../global.json) accepts stable .NET 10 SDK feature bands from 10.0.100 onward.

The solution's shared build settings are in [Directory.Build.props](../Directory.Build.props). See the [engineering guidelines](engineering-guidelines.md) before making project or configuration changes.

## Clone, restore, and build

```bash
git clone https://github.com/BugFactoryX/DesignPatterns.git
cd DesignPatterns
dotnet restore DesignPatterns.slnx
dotnet build DesignPatterns.slnx -c Release --no-restore
```

Use `-c Debug` to build the debug configuration.

## Interactive mode

```bash
dotnet run --project src/DesignPatterns.Console
```

Pick a category or **All Design Patterns**, then select a pattern. **Run Example** displays the output and execution result in the current terminal. After a failure, the menu reports the error and lets you run the example again or navigate away. **View Documentation** prints the guide as plain text in the terminal. **Back to Category** and **Back to Main Menu** return to the selected level.

## CLI mode

```bash
dotnet run --project src/DesignPatterns.Console -- --list
dotnet run --project src/DesignPatterns.Console -- --run Strategy
dotnet run --project src/DesignPatterns.Console -- --run "Chain of Responsibility"
dotnet run --project src/DesignPatterns.Console -- --run-all
dotnet run --project src/DesignPatterns.Console -- --help
```

Pattern names are case-insensitive. Quote names containing spaces. Exit code `0` means success, `1` means an example failed, and `2` means invalid arguments or an unavailable interactive terminal. The `--run-all` command attempts every registered example, shows passed and failed counts by category, and returns `1` if any example fails.

## Tests

```bash
dotnet test DesignPatterns.slnx -c Release --no-build
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run-all
```

Run the Release build above before using `--no-build`.

## Publish

```bash
dotnet publish src/DesignPatterns.Console -c Release
dotnet src/DesignPatterns.Console/bin/Release/net10.0/publish/DesignPatterns.Console.dll --list
```

On a machine with the .NET 10 runtime, run the published DLL by its path from any working directory. Keep the published `Patterns` and `Docs` folders alongside the application to use the documentation and comparison menus.
