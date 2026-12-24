# Common

The menu and CLI share the files in this folder to find and run the same set of examples.

1. [IPatternExample.cs](IPatternExample.cs) defines runner metadata and `RunAsync`, which accepts a line writer and the caller's cancellation token.
2. [ISynchronousPatternExample.cs](ISynchronousPatternExample.cs) lets immediate, in-memory examples keep their `Run` method. The default asynchronous entry point checks cancellation before invoking it.
3. [PatternCategory.cs](PatternCategory.cs) defines the classic and modern categories used in the menus and summary tables.
4. [PatternRegistry.cs](PatternRegistry.cs) registers each runner, rejects null entries, duplicate names and undefined categories, and supports category filtering and case-insensitive lookup. Display names must contain text and already be trimmed because the CLI trims input before lookup.

Follow one registration to its runner. The [registry tests](../../../tests/DesignPatterns.Tests/Common/PatternRegistryTests.cs) show the guarantees that menus and commands rely on.

[Console project](../README.md) · [Presentation](../Presentation/README.md) · [Pattern lessons](../Patterns/README.md)
