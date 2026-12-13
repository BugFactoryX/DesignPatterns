# Console application instructions

- Register each runner in [PatternRegistry](Common/PatternRegistry.cs). Use the same catalog for interactive and CLI execution.
- Keep menu navigation loop-based, allow repeated runs, and isolate each example's failure. Keep CLI flags, exit codes, and case-insensitive pattern names compatible.
- When a guide path or documentation lookup changes, verify that the viewer opens the guide as literal Markdown in both build and publish output. Follow the [packaging checks](../../CONTRIBUTING.md#verification).
- Keep examples local and offline. Databases, web hosts, containers, external services, dependency injection containers, and reflection-based registration are outside the console's scope.
