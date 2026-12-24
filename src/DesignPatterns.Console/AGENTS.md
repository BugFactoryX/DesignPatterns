# Console application instructions

- Apply [ARCH-001 through ARCH-004](../../docs/engineering-guidelines.md#architecture-and-dependency-boundaries) to startup, catalog composition, pattern logic, and presentation.
- Keep menu navigation loop-based, allow repeated runs, and isolate each example's failure. Keep CLI flags, exit codes, and case-insensitive pattern names compatible.
- For guide lookup changes, apply [REF-005](../../docs/engineering-guidelines.md#structural-changes-and-reference-integrity) and [TEST-003](../../docs/engineering-guidelines.md#verification-and-review) to the literal Markdown viewer in build and publish output. Follow the [packaging checks](../../CONTRIBUTING.md#verification).
- Keep examples local and offline. Databases, web hosts, containers, external services, dependency injection containers, and reflection-based registration are outside the console's scope.
