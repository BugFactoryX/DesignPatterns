# Contributing

Focused changes are easiest to review. Describe the learning goal or behavior that changes and which pattern or application route it affects.

1. Choose the [pattern category](src/DesignPatterns.Console/Patterns/README.md) or presentation component that owns the change.
2. Read the [project instructions](AGENTS.md) and follow their routing to the [engineering guidelines](docs/engineering-guidelines.md). Keep pattern logic independent of console rendering and register examples explicitly.
3. Update the example's guide and Mermaid class diagram alongside any role or behavior change. Use the [pattern template](docs/PATTERN_TEMPLATE.md) and check the relative links.
4. Add or adjust an xUnit test for the changed behavior and run the relevant CLI examples.

Run these checks before opening a pull request.

```bash
dotnet restore DesignPatterns.slnx
dotnet build DesignPatterns.slnx -c Release --no-restore
dotnet test DesignPatterns.slnx -c Release --no-build
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run-all
dotnet format DesignPatterns.slnx --verify-no-changes
git diff --check
```

For presentation or packaging changes, also test the menu and the published build. Include reproducible steps and the observed results in the pull request. [Getting Started](docs/GETTING_STARTED.md)

Inspect changed and untracked files for the applicable rule IDs, source and link alignment, and whitespace.
