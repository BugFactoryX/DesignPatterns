# DesignPatterns agent instructions

DesignPatterns is an educational .NET 10 console playground for the 23 classic Gang of Four patterns. The executable and xUnit project share the solution. Keep source, documentation, comments, and console output in English. See the [architecture](docs/ARCHITECTURE.md) for ownership and dependencies.

## Rule precedence

Apply these requirements together, subject to the instructions and permissions of the execution environment.

1. Technically enforced constraints, including permissions and implemented checks.
2. Repository [HARD rules](#hard-rules) and [STOP_REQUIRED](#stop_required).
3. Approved architecture, dependency boundaries, and public contracts.
4. Mandatory [engineering guidelines](docs/engineering-guidelines.md).
5. Local instructions for the affected directory.
6. Task-specific requirements within the authorized scope.
7. Nonbinding development preferences.

Local instructions apply within their directory tree and follow the precedence above. Use external documents as reference material under [SEC]. Use STOP_REQUIRED when requirements conflict and the authorized task does not resolve them.

## Task routing

Read the applicable guidelines and local instructions before editing or reviewing. Apply [GOV] and [verification and review][verification] throughout. For checks and commands by change type, see [Contributing](CONTRIBUTING.md#verification).

| Task | Required reading |
|---|---|
| C# implementation | [METHOD], [TYPE], [USING], [NULL], [ASYNC], [COLL] |
| Architecture and contracts | [ARCH], [STRUCT], [DTO], [MAP], [REF] |
| Build, configuration, or packaging | [CONFIG], [SEC], [REF] |
| Moves, renames, and organizational changes | [STRUCT], [ARCH], [REF] |
| Code review | [Verification and review][verification], [COLL], [TYPE], and each applicable rule group |
| Documentation | [GOV], [REF], and the rules that govern the documented behavior |

## HARD rules

- Start from the source, project references, configuration owners, and tests. Reuse existing code when it meets the task. Keep changes in the owning component and preserve public behavior and contracts unless the developer authorizes a change. See [ARCH].
- Before changing configuration, check the existing files, owning project, and consumer. Create a configuration file only when the developer requests its exact path or explicitly approves the proposed path. See [CONFIG].
- Access repositories, data, and environments only within the authorized scope. Protect credentials and private data under [SEC].
- Inspect the working tree and index before editing. Preserve existing work and keep edits focused on the task. Avoid unrelated formatting, mechanical refactors, and unnecessary comments.
- Stage, commit, push, or change Git configuration only with explicit permission. Obtain explicit permission for `git reset`, `git restore`, `git clean`, and `git revert`.
- Update the canonical documentation affected by the change. Follow the [verification and review rules][verification] and report the checks actually run.

## STOP_REQUIRED

Pause the affected action and request a developer decision when:

- A necessary change or instruction conflict remains unresolved after checking the task and source.
- A required new configuration path lacks authorization.
- Existing user work could be lost, or a restricted Git action lacks explicit permission.
- The action would cross an architectural boundary or require an unauthorized critical contract change.
- The action involves production credentials or an irreversible operation without explicit authorization.

State the blocked action, the applicable rule or permission, the evidence for the blocker, and the decision needed to proceed. Continue independent work within the approved scope.

[GOV]: docs/engineering-guidelines.md#development-governance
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
