# Test instructions

- Mirror the source categories. Keep registry, CLI, and runner checks under Common.
- Keep the test imports in [GlobalUsings.cs](GlobalUsings.cs). Use a file-local alias for a collision that only affects one fixture and document the reason.
- Name tests for the behavior and outcome. Separate arrange, act, and assert with blank lines.
- Test observable results, including relevant failure cases. Keep inputs repeatable and avoid network calls, real delays, global console changes, and mocking packages.
- Run the release test suite with dotnet test DesignPatterns.slnx -c Release. For a changed example, also run it through the application.
