# Tests

The xUnit project references the console application and exercises its public behavior. Pattern fixtures reflect the application categories.

- [Creational](Creational/README.md) tests construction, identity, and copying.
- [Structural](Structural/README.md) tests composition, access, and interoperability.
- [Behavioral](Behavioral/README.md) tests interaction, selection, and transitions.
- [Common](Common/README.md) tests the catalog and application entry paths.

Add focused tests beside the matching category and follow the [test instructions](AGENTS.md). Run from the repository root.

```bash
dotnet test DesignPatterns.slnx -c Release
```

The [CI workflow](../../.github/workflows/ci.yml) runs the suite and then executes the complete catalog through the CLI.
