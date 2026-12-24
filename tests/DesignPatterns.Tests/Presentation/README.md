# Presentation tests

These fixtures exercise the application through its supplied console, including the routes a learner uses to run examples and open packaged lessons.

The fixtures disable automatic profile enrichment so the terminal capabilities selected by each test stay consistent in GitHub Actions and local runs. The CLI tests capture plain text. The menu tests supply their own keys and select the ANSI support required by each scenario.

- [ConsoleApplicationTests.cs](ConsoleApplicationTests.cs) checks exit codes, caller cancellation, and guide lookup. It compares each example with its lesson output and repeats the run in the same application. The full catalog test verifies the scenario order and the totals for all six categories. Guide tests cover invalid folder names and caller cancellation before a guide read.
- [InteractiveMenuTests.cs](InteractiveMenuTests.cs) sends controlled keystrokes to the prompts and checks navigation, repeated runs, failure recovery, and preview hints at different terminal widths.
- [AsyncExample.cs](AsyncExample.cs) provides a scripted runner for the application's asynchronous completion and cancellation cases.

[Test project](../README.md) · [Console presentation](../../../src/DesignPatterns.Console/Presentation/README.md) · [Catalog tests](../Common/README.md)
