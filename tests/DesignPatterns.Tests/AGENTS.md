# Test instructions

- Mirror the source categories and component boundaries under [STRUCT-001 and STRUCT-006](../../docs/engineering-guidelines.md#project-structure-and-folder-organization). Keep catalog fixtures in Common and application, menu, and runner integration fixtures in Presentation.
- Apply the [global usings rules](../../docs/engineering-guidelines.md#global-usings) to this project's [GlobalUsings.cs](GlobalUsings.cs).
- Name tests for the behavior and outcome. Separate arrange, act, and assert with blank lines.
- Test observable results, including relevant failure cases. Keep inputs repeatable and avoid network calls, real delays, global console changes, and mocking packages.
- For test code changes, run the [Release test suite](../../CONTRIBUTING.md#verification). For a changed example, also run it through the application.
