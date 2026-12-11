# Presentation

[ConsoleApplication](ConsoleApplication.cs) starts menus or dispatches CLI operations. [MainMenu](MainMenu.cs) handles the top-level choices. [PatternMenu](PatternMenu.cs) manages category and pattern navigation. [PatternRenderer](PatternRenderer.cs) renders examples, the catalog, and the packaged Markdown.

These components use Spectre.Console and the [Common](../Common/README.md) catalog and runner contract. Keep examples behind the renderer, keep prompts inside the menu loops, and verify CLI modes and exit codes when adding an option. [Getting Started](../../../docs/GETTING_STARTED.md)

The application passes its console to the menus and renderer. The renderer displays each scenario and passes the selected runner a line writer for that console. It reports each run's outcome and preserves the passed and failed counts for CLI run-all.
