# GitHub Actions workflows

[ci.yml](ci.yml) runs after pushes and on pull requests. The Ubuntu job checks out the code with read-only repository access, installs the .NET 10 SDK, and uses the same [solution](../../DesignPatterns.slnx) as local development.

## Read the checks in order

1. **Restore and build.** Restore the console and test dependencies, then compile both projects in Release.
2. **Run the unit tests.** Use the finished build to check pattern behavior, catalog lookups, CLI output, and menu navigation. [Test project](../../tests/DesignPatterns.Tests/README.md)
3. **Run every example.** The `--run-all` command exercises the whole catalog. [ConsoleApplication.cs](../../src/DesignPatterns.Console/Presentation/ConsoleApplication.cs) returns exit code `1` when any example fails.

If a job fails, start with the log for its first failed step. Run the matching [local command](../../CONTRIBUTING.md#verification) and check the [CLI exit codes](../../docs/GETTING_STARTED.md#cli-mode) if the smoke step failed.

[Project home](../../README.md) · [GitHub guide](../GITHUB_GUIDE.md)
