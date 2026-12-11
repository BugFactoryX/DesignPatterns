# Common tests

Catalog tests verify counts, category filters, unique names, metadata, and lookup. [PatternRegistryTests](PatternRegistryTests.cs)

CLI tests compare all 23 documented example outputs with the supplied console's captured output. Controlled failures exercise exit codes, continued execution, and actual summary counts. [ConsoleApplicationTests](ConsoleApplicationTests.cs)

Interactive tests feed keystrokes through the menu prompts and verify navigation, example output, failure recovery, and packaged guides. [InteractiveMenuTests](InteractiveMenuTests.cs)

These fixtures depend on the application project and xUnit. Keep new catalog, entry point, or menu checks separate from the [pattern behavior tests](../README.md).
