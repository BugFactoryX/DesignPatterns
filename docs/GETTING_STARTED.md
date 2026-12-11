# Getting Started

## Prerequisites

Install the .NET 10 SDK for your operating system and make sure Git is available. The SDK includes the tools needed to build, test, and run projects. Open PowerShell, Bash, or another terminal and check the installation. [Download .NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```bash
dotnet --version
git --version
```

The repository selects stable .NET 10 SDK feature bands from 10.0.100 onward. [SDK selection](../global.json)

## Clone, restore, and build

1. Clone the `main` branch and enter the project folder.

   ```bash
   git clone --branch main https://github.com/BugFactoryX/DesignPatterns.git
   cd DesignPatterns
   ```

2. Restore the package references declared by both projects in the solution.

   ```bash
   dotnet restore DesignPatterns.slnx
   ```

3. Compile the console and tests in Release. The restore step has already supplied the packages, so this build can use `--no-restore`.

   ```bash
   dotnet build DesignPatterns.slnx -c Release --no-restore
   ```

Run the remaining commands from the directory containing `DesignPatterns.slnx`.

## Interactive mode

Start the compiled application in an interactive terminal with ANSI support.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build
```

1. Use the arrow keys to select **All Design Patterns** or a category, then press Enter. Each category explains the problems it introduces.
2. Pick a pattern such as **Builder**. Its details show the lesson difficulty, what it shows, and the scenario. Choose **Run Example** to see the actual result.
3. Select **View Documentation** for the full lesson with emphasized headings. Scroll up to read earlier sections. The GitHub version renders the diagrams and gives you links to follow.
4. Choose **Back to Category** to browse the previous list or **Back to Main Menu** for **Compare Patterns** and **Run All Examples**. Choose **Exit** to return to the shell.

> [!TIP]
> If the terminal cannot open the menu, use one of the CLI commands below. This also works when input is redirected or when running in CI.

See the console menu and execution screenshots in the [repository overview](../README.md#console-application).

## CLI mode

The first `--` separates options for `dotnet run` from the application's own arguments. Pattern names are case-insensitive. Quote names containing spaces.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --list
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Strategy
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run "Chain of Responsibility"
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Timeout
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run "Transactional Inbox"
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run-all
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --help
```

| Option | Result |
|---|---|
| `--list` | Shows pattern names, categories, and descriptions. |
| `--run <name>` | Runs one selected example and reports its result. |
| `--run-all` | Attempts the entire catalog, reports category and overall totals, and names any failed examples. |
| `--help` | Prints usage and available options. |

Exit code `0` means success. Code `1` means an example failed. Code `2` means invalid arguments or a missing terminal capability for interactive mode.

## Run the tests

Run the suite against the Release build created above. The smoke command then runs all 38 console examples so you can also verify their visible behavior.

```bash
dotnet test DesignPatterns.slnx -c Release --no-build
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run-all
```

If you change source code, build again before using `--no-build`. See what the fixtures cover in the [test project guide](../tests/DesignPatterns.Tests/README.md).

## Publish

Create a distributable folder, then run its executable assembly to list the patterns.

```bash
dotnet publish src/DesignPatterns.Console -c Release
dotnet src/DesignPatterns.Console/bin/Release/net10.0/publish/DesignPatterns.Console.dll --list
```

On a machine with the .NET 10 runtime, you can invoke the published DLL by its path from any working directory. Keep its `Patterns` and `Docs` folders beside it so the documentation and comparison menus can find their guides.

[Repository home](../README.md) · [Learning path](../README.md#learning-path) · [Documentation](README.md)
