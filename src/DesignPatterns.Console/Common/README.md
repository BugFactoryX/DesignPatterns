# Common

The menu and CLI share the files in this folder to find and run the same set of examples.

1. [IPatternExample.cs](IPatternExample.cs) defines what every runner supplies, including its name, category, scenario, and a method that writes output through a caller-supplied delegate.
2. [PatternCategory.cs](PatternCategory.cs) defines the classic and modern categories used in the menus and summary tables.
3. [PatternRegistry.cs](PatternRegistry.cs) registers each runner, rejects duplicate names and undefined categories, and lets callers filter by category or look up a name without matching its case.

Follow one registration to its runner. The [registry tests](../../../tests/DesignPatterns.Tests/Common/PatternRegistryTests.cs) show the guarantees that menus and commands rely on.

[Console project](../README.md) · [Presentation](../Presentation/README.md) · [Pattern lessons](../Patterns/README.md)
