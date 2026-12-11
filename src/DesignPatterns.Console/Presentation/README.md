# Presentation

These files handle terminal input and output. Both the CLI and the interactive menus await pattern execution through the renderer. The same cancellation token reaches the prompt, guide read, or runner selected by the user.

| File | Follow it to see |
| --- | --- |
| [ConsoleApplication.cs](ConsoleApplication.cs) | How arguments select an action, how startup checks terminal capabilities, and what each exit code means. |
| [MainMenu.cs](MainMenu.cs) | How category choices, comparisons, About, and all-example execution are offered to the user. |
| [PatternMenu.cs](PatternMenu.cs) | How to select a pattern, run it again, read its lesson, and return to the previous menu. |
| [PatternRenderer.cs](PatternRenderer.cs) | How the same console receives runner output, failure messages, run totals, and the packaged Markdown. |

Start with [one interactive run](../../../docs/GETTING_STARTED.md#interactive-mode). Trace its choices through the two menus. Then run the same pattern with `--run` and follow the CLI route into the same renderer.

[Architecture](../../../docs/ARCHITECTURE.md#startup-and-execution) · [Menu and CLI tests](../../../tests/DesignPatterns.Tests/Common/README.md)
