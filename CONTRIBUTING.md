# Contributing

Focused changes are easiest to review. Describe the learning goal or behavior that changes and which pattern or application route it affects.

1. Choose the [pattern category](src/DesignPatterns.Console/Patterns/README.md) or presentation component that owns the change.
2. Read the [project instructions](AGENTS.md) for affected paths, workflow selection, and the applicable engineering rules.
3. Update the example's guide and Mermaid class diagram alongside any role or behavior change. Compare its `Expected Output` with the actual runner, and check learning-path links if the lesson order changes. [Pattern lesson template](docs/PATTERN_TEMPLATE.md)
4. For code behavior changes, add or adjust an xUnit test and run the relevant CLI examples.

## Verification

For documentation-only changes, verify affected links, diagrams, and examples. Run the relevant commands when you change a documented command or result. For instruction changes, check [agent discovery](docs/AGENT_COMPATIBILITY.md#verify-instruction-loading). Report observed results and any missing evidence. [Engineering verification rules](docs/engineering-guidelines.md#verification-and-review)

For code changes, run these checks from the repository root before opening a pull request. The SDK selection comes from [global.json](global.json). Install a compatible .NET 10 SDK and confirm it with `dotnet --version`.

```bash
dotnet restore DesignPatterns.slnx
dotnet build DesignPatterns.slnx -c Release --no-restore
dotnet test DesignPatterns.slnx -c Release --no-build
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run-all
dotnet format DesignPatterns.slnx --verify-no-changes
git diff --check
```

For presentation or packaging changes, also test the menu and the published build. Include reproducible steps and the observed results in the pull request. [Getting Started](docs/GETTING_STARTED.md)

Inspect changed and untracked files for the applicable rule IDs, source and link alignment, and whitespace.

### Windows checkouts and LF line endings

On Windows, Git can check out files with CRLF when `core.autocrlf=true`, even when the committed files use LF. The formatter checks the working copy against the LF rule in `.editorconfig`. [EditorConfig rules](.editorconfig)

```bash
git config --show-origin --get core.autocrlf
git ls-files --eol -- '*.cs'
```

In `git ls-files --eol`, `i/lf` means the index uses LF and `w/crlf` means the working copy uses CRLF. On a clean checkout the index reflects the committed files. [Git line-ending fields](https://git-scm.com/docs/git-ls-files)

For a separate LF checkout of the committed branch, run these commands from the parent directory of `DesignPatterns`. Use the branch you want to verify in place of `main`, and confirm `i/lf` and `w/lf` for the C# files before running the formatter.

```bash
git -c core.autocrlf=false -c core.eol=lf clone --no-hardlinks --branch main DesignPatterns DesignPatterns-lf
cd DesignPatterns-lf
git ls-files --eol -- '*.cs'
dotnet format DesignPatterns.slnx --verify-no-changes
```

The `git -c` options apply to the clone command only. For uncommitted changes, run the same check in a separate LF copy that includes those edits.

[GitHub Actions checks and other controls](.github/workflows/README.md#controls)

[Repository home](README.md) · [Documentation](docs/README.md)
