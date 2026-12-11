# Common tests

Read these fixtures when a change affects the catalog, CLI, or menu. They drive the same entry points that a person uses.

1. [PatternRegistryTests.cs](PatternRegistryTests.cs) checks counts, categories, complete runner metadata, and lookup rules. It covers duplicate names and undefined categories.
2. [ConsoleApplicationTests.cs](ConsoleApplicationTests.cs) captures command output, checks exit codes, summary counts, and caller cancellation, and compares every registered example with its lesson output. Start with a single `--run` case, then read the run-all failure cases.
3. [InteractiveMenuTests.cs](InteractiveMenuTests.cs) sends keystrokes to the prompts. Follow a case from the category list into a pattern guide and back. Other cases verify repeated runs, failure recovery, and preview hints at different terminal widths.

[Test project](../README.md) · [Console presentation](../../../src/DesignPatterns.Console/Presentation/README.md)
