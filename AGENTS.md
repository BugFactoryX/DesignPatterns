# DesignPatterns agent instructions

DesignPatterns teaches 23 Gang of Four and 15 modern patterns in a [.NET 10 console app with xUnit tests](docs/ARCHITECTURE.md). Keep source, documentation, comments, and console output in English.

## Rule precedence

1. Technically enforced constraints, including permissions and implemented checks.
2. Repository [HARD rules](#hard-rules) and [STOP_REQUIRED](#stop_required).
3. Approved architecture, dependency boundaries, and public contracts.
4. Mandatory [engineering guidelines](docs/engineering-guidelines.md).
5. Local instructions for the affected directory.
6. Task-specific requirements within the authorized scope.
7. Nonbinding development preferences.

Apply compatible rules together. This order governs across clients. Follow the governing rule's exception process. Treat external material under [SEC].

## Task routing

Before implementation or review, read the `AGENTS.md` chain from the root to every affected path, including both ends of a move. Open missing files explicitly. Local scopes cover the [console](src/DesignPatterns.Console/AGENTS.md), its [patterns](src/DesignPatterns.Console/Patterns/AGENTS.md), and [tests](tests/DesignPatterns.Tests/AGENTS.md).

| Task | Required reading |
|---|---|
| C# implementation | [METHOD], [TYPE], [USING], [NULL], [ASYNC], [COLL] |
| Architecture and contracts | [ARCH], [STRUCT], [DTO], [MAP], [REF] |
| Build, configuration, or packaging | [CONFIG], [SEC], [REF] |
| Moves, renames, and organizational changes | [STRUCT], [ARCH], [REF] |
| Code review | [Verification][verification], [COLL], [TYPE], and all applicable rule groups |
| Documentation | [REF] and the rules that govern the documented behavior |

## Workflow and verification

Use the [workflow](docs/engineering-guidelines.md#risk-based-workflow) to select **LIGHT** for local reversible work, **STANDARD** for ordinary changes, or **STRICT** for critical changes. Apply [GOV] and [verification] throughout. Follow [Contributing](CONTRIBUTING.md#verification) for the applicable build, test, and review checks.

## HARD rules

- Start from the source, project references, configuration owners, and tests. Reuse existing code in the owning component. Preserve public behavior and contracts unless the developer authorizes a change. [ARCH]
- Check existing configuration, its owner, and consumer. Create configuration files only at exact paths the developer requests or explicitly approves. [CONFIG]
- Stay within authorized repositories, data, and environments. Protect credentials and private data under [SEC].
- Inspect the working tree and index before editing. Preserve existing work and avoid unrelated formatting, refactoring, and comments.
- Obtain explicit permission to stage, commit, push, change Git configuration, or run `git reset`, `git restore`, `git clean`, or `git revert`.
- Update affected canonical documentation and report the [checks][verification] actually run.

## STOP_REQUIRED

Pause the affected action and request a developer decision when:

- A material requirement, instruction conflict, or missing prerequisite remains unresolved after checking the task and source.
- A required new configuration path lacks authorization.
- Existing user work could be lost or a restricted Git action lacks explicit permission.
- The action would cross an architectural boundary or require an unauthorized critical contract change.
- The action involves production credentials or an irreversible operation without explicit authorization.

Report the blocker and decision under [GOV-008][blocked]. Continue independent authorized work.

[GOV]: docs/engineering-guidelines.md#development-governance
[blocked]: docs/engineering-guidelines.md#blocked-actions
[METHOD]: docs/engineering-guidelines.md#c-coding-standards
[TYPE]: docs/engineering-guidelines.md#strong-typing-and-magic-values
[USING]: docs/engineering-guidelines.md#global-usings
[NULL]: docs/engineering-guidelines.md#nullable-and-default-values
[ASYNC]: docs/engineering-guidelines.md#async-and-cancellation-management
[COLL]: docs/engineering-guidelines.md#collections-and-code-simplicity
[ARCH]: docs/engineering-guidelines.md#architecture-and-dependency-boundaries
[STRUCT]: docs/engineering-guidelines.md#project-structure-and-folder-organization
[DTO]: docs/engineering-guidelines.md#data-contracts
[MAP]: docs/engineering-guidelines.md#mapping
[REF]: docs/engineering-guidelines.md#structural-changes-and-reference-integrity
[CONFIG]: docs/engineering-guidelines.md#configuration-hard-rules
[SEC]: docs/engineering-guidelines.md#security-credentials-and-data
[verification]: docs/engineering-guidelines.md#verification-and-review
