# Common

The runner contract exposes the name, description, scenario, and category. The renderer supplies an `Action<string>` to `Run` so the runner can emit plain-text lines through the active console. [IPatternExample](IPatternExample.cs)

The registry owns the explicit, read-only catalog. It finds names case-insensitively, filters by category, and rejects duplicate names and undefined categories at registration. [PatternRegistry](PatternRegistry.cs) · [PatternCategory](PatternCategory.cs)

Presentation consumes the catalog. Each runner implements the contract. Domain types belong in their pattern folders. Add a new runner once in the registry and check that its display name is unique. See the [architecture guide](../../../docs/ARCHITECTURE.md) and [registry tests](../../../tests/DesignPatterns.Tests/Common/PatternRegistryTests.cs).
