# AICore governance migration

This record maps the read-only AICore source to the [DesignPatterns engineering guidelines](engineering-guidelines.md). The source hierarchy is `AGENTS.md` → `docs/engineering-guidelines.md`. AICore's Copilot instructions were a link to the root, and there were no nested AICore `AGENTS.md` files in the source checkout. The hidden `.codex/config.toml` configures only the AICore benchmark MCP host.

## Rules and disposition

| Rule group | AICore source | Disposition | Application in DesignPatterns |
|---|---|---|---|
| GOV-001–006 | `docs/engineering-guidelines.md` | Adopted, with context adapted | Preserve compliance, report deviations, and validate changes against the console's architecture and contracts. |
| HARD and STOP_REQUIRED | `AGENTS.md` | Adopted | Retain precedence, scope, configuration approval, Git, and stop boundaries. |
| METHOD-001–010 | `docs/engineering-guidelines.md` | Adopted, with METHOD-010 adapted | Apply member order, braces, abstraction, result use, and explicit effects. Validate inputs on the console or CLI path that needs them. |
| TYPE-001–009 | `docs/engineering-guidelines.md` | Adopted, with TYPE-004 and TYPE-005 adapted | Preserve typed control values and external strings. English messages belong to the console presentation layer. |
| USING-001–005 | `docs/engineering-guidelines.md` and project `GlobalUsings.cs` files | Adopted | Each project declares its imports. A file-specific alias is reserved for an actual collision. |
| NULL-001–003 | `docs/engineering-guidelines.md` | Adopted | Preserve intentional absence and validate failures without suppression. |
| COLL-001–007 | `docs/engineering-guidelines.md` | Adopted | Prefer typed lists at this scale. The flyweight cache keeps a keyed collection and uses a named value key. |
| ASYNC-001–006 | `docs/engineering-guidelines.md` | Adopted | Apply token, execution, lifetime, and ownership rules on any asynchronous path. |
| STRUCT-001–008 | `docs/engineering-guidelines.md` and `docs/architecture.md` | Adapted | Keep the existing projects and functional groupings. Align folder, source, namespace, and guide names. |
| ARCH-001–004 | `docs/engineering-guidelines.md` and `docs/architecture.md` | Adapted | Preserve dependency direction, pattern independence, explicit composition, and the minimal console entry point. |
| REF-001–006 | `docs/engineering-guidelines.md` | Adopted, with REF-004 and REF-005 adapted | Validate explicit registrations, project references, and exact documentation paths and copy rules. |
| DTO-001–003 and MAP-001–003 | `docs/engineering-guidelines.md` | Adopted where applicable | Use typed business contracts and explicit mapping across genuine architecture boundaries. Keep in-pattern interface operations natural. |
| SEC-001, 002, 004–007 | `docs/engineering-guidelines.md` | Adopted or adapted | Retain least privilege, sensitive-data protection, trusted validation, and authorization. |
| SEC-003 | `docs/engineering-guidelines.md` | Omitted | The OAuth and session lifecycle belongs to AICore's provider integrations. |
| CONFIG-001–011 | `docs/engineering-guidelines.md`, `Directory.Build.props`, `.editorconfig`, and `docs/configuration.md` | Adopted or adapted | Centralize shared build properties and retain approved-path and ownership rules. Typed runtime JSON and binding rules apply only when such a configuration exists. |
| Verification and review | `docs/engineering-guidelines.md` | Adapted | Check both console entry points, build and publish resources, untracked source, format, tests, and all examples. |
| CLIENT-001–009, ELASTIC-001, MCP-001–004, BENCH-001–004 | `docs/engineering-guidelines.md` and `.codex/config.toml` | Omitted | External clients, Elasticsearch indexing, MCP, and benchmarks belong to AICore's runtime and tooling. |
| AICore project layers and application assets | `docs/architecture.md`, `docs/configuration.md`, `Directory.Packages.props`, and `NuGet.Config` | Omitted | The console retains its own project layout, pinned dependencies, and packaged educational resources. AICore's application code, providers, prompts, and data stores remain in AICore. |

AICore's `docs/engineering-guidelines.md` SHA-256 at migration was `B1C29F8293680CBB48E97E2D65FFF1D0A2C64B34632EF46220FCCABB0611A694`.

## Repository layout

The migration aligned the Chain of Responsibility folder, namespace, runner, and test filename on `ChainOfResponsibility`. The catalog uses Chain of Responsibility for the display name and CLI input. The architecture guide records the two projects, category folders, and shared build settings. [Project layout](ARCHITECTURE.md#project-layout)
