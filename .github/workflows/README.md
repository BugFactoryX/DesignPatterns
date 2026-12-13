# GitHub Actions workflows

[ci.yml](ci.yml) runs after pushes and on pull requests. The Ubuntu job checks out the code with read-only repository access, installs the .NET 10 SDK, and uses the same [solution](../../DesignPatterns.slnx) as local development.

## Read the checks in order

1. **Restore and build.** Restore the console and test dependencies, then compile both projects in Release.
2. **Run the unit tests.** Use the finished build to check pattern behavior, catalog lookups, CLI output, and menu navigation. [Test project](../../tests/DesignPatterns.Tests/README.md)
3. **Run every example.** The `--run-all` command exercises the whole catalog. [ConsoleApplication.cs](../../src/DesignPatterns.Console/Presentation/ConsoleApplication.cs) returns exit code `1` when any example fails.

If a job fails, start with the log for its first failed step. Run the matching [local command](../../CONTRIBUTING.md#verification) and check the [CLI exit codes](../../docs/GETTING_STARTED.md#cli-mode) if the smoke step failed.

## Controls

| Mechanism | What the checkout establishes |
| --- | --- |
| Compiler and MSBuild | The shared properties enable nullable analysis and disable implicit usings. The solution and project references define the compiled dependency graph. Project-wide import ownership and boundaries between folders in the console still require review. [Build properties](../../Directory.Build.props) · [Solution](../../DesignPatterns.slnx) |
| Editor and formatter | EditorConfig supplies style settings, including suggestion-level brace and namespace rules. Contributors run the local format check. [EditorConfig](../../.editorconfig) · [Local verification](../../CONTRIBUTING.md#verification) |
| GitHub Actions | Restore, Release build, tests, and CLI smoke checks affect the CI job result. The workflow token has read access to repository contents. [Workflow](ci.yml) |
| Review and approvals | The Markdown rules govern scope, architecture, and approvals. The checkout supplies no repository hook, dedicated governance check, or CODEOWNERS file. Merge requirements depend on GitHub administration and are outside the evidence in this checkout. [Repository instructions](../../AGENTS.md) |

Build and publish output (`bin/`, `obj/`, test results, and `artifacts/`) is ignored. Make durable changes in tracked source or the owning build definition. [Git ignore rules](../../.gitignore)

[Project home](../../README.md) · [GitHub guide](../GITHUB_GUIDE.md)
