# DesignPatterns governance

The [repository instructions](../AGENTS.md) define the scope and precedence of the rules. The [engineering guidelines](engineering-guidelines.md) own the detailed standards, risk levels, approval requirements, and verification criteria.

## How the project applies the rules

| Area | DesignPatterns practice |
| --- | --- |
| [Console](../src/DesignPatterns.Console/AGENTS.md) | The menu and CLI share one registry. Presentation owns terminal output and reads the guides from the application directory. |
| [Pattern lessons](../src/DesignPatterns.Console/Patterns/AGENTS.md) | Each runner creates fresh scenario objects and writes plain text. The guide explains the same participants, calls, and results. |
| [Tests](../tests/DesignPatterns.Tests/AGENTS.md) | The xUnit project mirrors the six categories. Its fixtures check pattern behavior, catalog membership, documented output, and presentation routes. |

## Reviewing a lesson change

For a change to the Timeout lesson, read the root, console, pattern, and test instructions. Trace the deadline and caller token through the [runner](../src/DesignPatterns.Console/Patterns/Resilience/Timeout/TimeoutExample.cs) and its [tests](../tests/DesignPatterns.Tests/Resilience/TimeoutTests.cs). Check that the [lesson](../src/DesignPatterns.Console/Patterns/Resilience/Timeout/README.md) explains the observed result and who owns the pending work.

Use the [risk-based workflow](engineering-guidelines.md#risk-based-workflow) to decide which approvals and checks apply. The [CI job](../.github/workflows/ci.yml) restores, builds, and tests the solution. For a resource change, also check guide lookup in the build and publish directories as described in [Contributing](../CONTRIBUTING.md#verification).

[Architecture](ARCHITECTURE.md) · [Agent compatibility](AGENT_COMPATIBILITY.md) · [Documentation](README.md)
