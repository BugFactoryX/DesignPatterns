# IACore governance migration

This adoption record traces the IACore export into the [DesignPatterns engineering guidelines](engineering-guidelines.md). The [repository instructions](../AGENTS.md) define the active rules and their precedence.

## Evidence and scope

- The DesignPatterns baseline was a clean `main` working tree and index at `8340ab1d641a1abdf33069731831d77380263d6f`, matching the local `origin/main` reference. The inventory included all tracked paths, 77 Markdown files, four `AGENTS.md` files, one Copilot entry point, and one GitHub Actions workflow.
- The [solution](../DesignPatterns.slnx), [console project](../src/DesignPatterns.Console/DesignPatterns.Console.csproj), [registry](../src/DesignPatterns.Console/Common/PatternRegistry.cs), and [xUnit project](../tests/DesignPatterns.Tests/DesignPatterns.Tests.csproj) establish the target. It is an offline .NET 10 console app using Spectre.Console, with 38 lessons, a shared CLI and interactive catalog, and packaged Markdown. Its storage and messaging examples use in-process objects. Its dependencies supply no application LLM, MCP, search service, database, web host, worker, or benchmark.
- The `IACore-Governance-Export.zip` snapshot records IACore commit `f76aa4491db8086f90770a784084a66dad4a58ea`. Its SHA-256 is `50a0fc2ee8e1534b223be5257202d6d10cadb1bdee58c4cbe0c4f8e2a7d74a25`. The CRC check passed, and the 24 files in `Source/` matched the hashes in `Evidence/tracked-files.tsv`. The export includes two scoped `AGENTS.md` files, one for Modules and one for Benchmark, plus the Benchmark MCP registration.
- The rule register, original `Source/` files, portable template, document relationships, file and link inventories, workflow, and enforcement notes informed the comparison. The three research reports informed progressive disclosure, risk-based workflow, and the distinction between instructions and controls. Current vendor documentation establishes the [platform behavior](AGENT_COMPATIBILITY.md).

## Changes to the target

- The root now routes implementation and review through every affected path. The three existing local scopes retain console, lesson, and test rules. Claude's import and the existing Copilot entry point lead to the same guidance.
- The engineering guide owns the workflow, STOP report, evidence rules, and standards. Approval of individual actions still follows the root HARD rules. Repeated review checklists and local references point to their canonical sections.
- The earlier root overview was limited to the classic lessons. The earlier wording of `ARCH-001` also put Spectre.Console in runners, while the implementation and [approved architecture](ARCHITECTURE.md#registry-and-dependencies) place rendering in presentation and pass a plain-text writer to runners.
- The earlier migration inventory recorded a source checkout with no nested instructions. Its source engineering guide had SHA-256 `B1C29F8293680CBB48E97E2D65FFF1D0A2C64B34632EF46220FCCABB0611A694`. The export tracked here is a later snapshot with two nested scopes and a different guide hash.
- The previous migration aligned the Chain of Responsibility folder, namespace, runner, and test filename on `ChainOfResponsibility`. The display name and CLI input remain `Chain of Responsibility`. [Project layout](ARCHITECTURE.md#project-layout)

## Original rule IDs

`PORTABLE` applies as written. `ADAPT_REQUIRED` needs target-specific wording or scope. `ALREADY_COVERED` means the target already provided equivalent guidance. `NOT_APPLICABLE` means the source prerequisite is absent. `CONFLICT` records an incompatibility with an approved target rule. Ranges include each numbered ID. Look up any ID verbatim in the archive's `GOVERNANCE_RULES.md` for its original file, scope, and exceptions.

| IACore IDs | Disposition | DesignPatterns decision |
| --- | --- | --- |
| GOV-001–006 | ALREADY_COVERED | Retain development governance, compliance checks, and rule integrity. [Governance][gov] · [Review][review] |
| GOV-007 | ADAPT_REQUIRED | Apply LIGHT, STANDARD, and STRICT using the console project's risks and verification paths. [Workflow][workflow] |
| GOV-008 | PORTABLE | Use the structured report and resume only when the actual blocker is resolved. [Blocked actions][stop] |
| GOV-009 | ADAPT_REQUIRED | Use the root, three existing local scopes, and client entry points for the shared rules. [Instruction ownership][instructions] |
| METHOD-001–010 | ALREADY_COVERED | Retain method, result, and side-effect rules. METHOD-010 already addresses validation on a console command path. [C# standards][method] |
| USING-001–005 | ALREADY_COVERED | Each project owns its imports and documented exceptions. [Global usings][using] |
| NULL-001–003 | ALREADY_COVERED | Keep meaningful absence and explicit failure handling. [Nullable values][nullable] |
| COLL-001–007 | ALREADY_COVERED | Prefer readable typed collections. Keep justified keyed caches and set semantics. [Collections][collections] |
| TYPE-001–009 | ALREADY_COVERED | Retain typed decisions, wire compatibility, declaration checks, and console-owned messages. [Strong typing][types] |
| ASYNC-001–006 | ALREADY_COVERED | Retain native async, cancellation propagation, timeout ownership, finalization, and task lifetime. [Async][async] |
| ARCH-001 | ADAPT_REQUIRED | Define dependency direction for the two projects and keep rendering with presentation. [Architecture rules][architecture] |
| ARCH-002–004 | ALREADY_COVERED | The owning lesson makes decisions, the catalog composes examples, and startup delegates. [Architecture rules][architecture] |
| ARCH-005 | ADAPT_REQUIRED | Reuse shared behavior and typed contracts at real boundaries while keeping lessons self-contained. [Architecture rules][architecture] |
| DTO-001–003, MAP-001–003 | ALREADY_COVERED | Apply typed models and explicit mapping at actual boundaries. Preserve natural types inside a lesson and approval for mapping frameworks. [Contracts][dto] · [Mapping][map] |
| CLIENT-001–009 | NOT_APPLICABLE | Provider models, HTTP/SSE clients, transport errors, retries, and authentication isolation apply to external clients. Console retry and timeout lessons are local demonstrations. |
| CONFIG-001–011 | ALREADY_COVERED | The target already defines exact-path approval, ownership, consolidation, and security. Retain the existing conditional conventions for .NET Options and runtime JSON variants. [Configuration][config] |
| ELASTIC-001, SEARCH-008 | NOT_APPLICABLE | Index, seeding, and query semantics belong to the IACore search service. Registry lookup uses the local catalog. |
| DB-001–002 | NOT_APPLICABLE | The solution contains no generated data access, schema migrations, or stored procedures. |
| SEC-001–002, SEC-004–007 | ALREADY_COVERED | Keep credential ownership, redaction, data boundaries, untrusted-input handling, and authorization policy. [Security][security] |
| SEC-003 | NOT_APPLICABLE | The console has no OAuth or session lifecycle. |
| AI-001–004 | NOT_APPLICABLE | Model interpretation, effective prompts, tool contracts, prompt regressions, and natural-language fallback belong to IACore runtime behavior. |
| MCP-001–004, BENCH-001–004 | NOT_APPLICABLE | The console has no MCP host, benchmark, evaluation fixtures, admission, or stored measurement results. |
| STRUCT-001–008, REF-001–006 | ALREADY_COVERED | Retain proportional organization, move planning, project references, explicit registration, and exact Markdown paths. [Structure][structure] · [References][references] |
| TEST-001–003 | ADAPT_REQUIRED | Require relevant deterministic coverage, attribute failures to observed stages, and match evidence to the runner, CLI, menu, or package claim. [Verification][review] |

The 120 IDs resolve to 1 PORTABLE, 7 ADAPT_REQUIRED, 86 ALREADY_COVERED, 26 NOT_APPLICABLE, and 0 CONFLICT. The rendering inconsistency above was internal to DesignPatterns and was resolved using its existing architecture.

## Unnumbered governance provisions

The numbers below are heading lines in the archived `GOVERNANCE_RULES.md`. A range covers all entry headings beginning within it. Each entry supplies the corresponding original `Source/` file and line.

| Archive heading lines | Disposition | DesignPatterns decision |
| --- | --- | --- |
| 1863 | ALREADY_COVERED | Root precedence and approval boundaries. [Precedence](../AGENTS.md#rule-precedence) |
| 1886, 1943, 1988, 2011 | ADAPT_REQUIRED | Route every affected path. Preserve scope and STOP decisions with the console's actual dependencies. [Routing](../AGENTS.md#task-routing) · [STOP](../AGENTS.md#stop_required) · [Architecture](ARCHITECTURE.md) |
| 1913–1928, 1958–1973 | ALREADY_COVERED | Scope, contracts, configuration path approval, Git, and documentation. [HARD rules](../AGENTS.md#hard-rules) |
| 2026 | NOT_APPLICABLE | Prompt and extraction evidence uses IACore MCP. |
| 2041, 2071–2116 | ALREADY_COVERED | Canonical rules, editor settings, and planning for structure, async, imports, effects, and collections. [Planning][plan] |
| 2056, 2131 | ADAPT_REQUIRED | Use the selected workflow and trace build settings, their consumers, and packaged resources. [Planning][plan] · [Workflow][workflow] |
| 2146–2161, 2206 | ALREADY_COVERED | Naming, LINQ, and conditional nesting of existing JSON variants. [C# standards][method] · [Configuration][config] |
| 2176–2191, 2221 | NOT_APPLICABLE | DI host entry points and lifetime registration, plus controlled prompt benchmarks. |
| 2236–2266, 2296–2311 | ALREADY_COVERED | Organization, structural impact, source-based documentation, actual enforcement, and approval for new controls. [Structure][structure] · [References][references] · [Governance][gov] |
| 2281 | ADAPT_REQUIRED | Keep scoped agent rules for local work. Runtime prompt rules have no consumer. [Instruction ownership][instructions] |
| 2326, 2356 | NOT_APPLICABLE | Model and provider ownership, plus authoritative vehicle catalog evidence. |
| 2341, 2371–2401 | ALREADY_COVERED | Solution verification, diff, structure, and effective settings. [Verification][review] |
| 2416, 2491, 2551, 2596 | NOT_APPLICABLE | Elasticsearch, seeding, search review, and MCP/benchmark verification and review. |
| 2431–2476, 2506–2536, 2566–2581, 2611–2626 | ALREADY_COVERED | Async, security, C#, collections, contracts, structure, configuration, findings, and final report. [Verification][review] |
| 2641 | PORTABLE | Use the real root import with inherited routing. [Claude entry point](../CLAUDE.md) |
| 2658, 2673, 2733 | ALREADY_COVERED | Copilot routing and inherited root instructions for local scopes. [Copilot](../.github/copilot-instructions.md) · [Root](../AGENTS.md#task-routing) |
| 2688–2718, 2748–2763 | NOT_APPLICABLE | Module execution, prompt/parser, search gates, Benchmark CLI/MCP, fixtures, and resume. |

## Application procedures and technical settings

The 47 application entries and 24 technical entries are separate from the rule IDs. Heading lines use the same archive coordinates.

| Archive heading lines | Disposition | DesignPatterns decision |
| --- | --- | --- |
| 2780–2885 | NOT_APPLICABLE | OAuth setup, benchmark approval, and saved prompt measurements. |
| 2900, 2991, 3816, 3949 | ADAPT_REQUIRED | Use the target's local SDK, solution, console smoke and publish checks, and MSBuild-owned lesson resources. [Setup](GETTING_STARTED.md) · [Architecture](ARCHITECTURE.md#registry-and-dependencies) |
| 2945–2974, 3019–3228 | NOT_APPLICABLE | API/session boundaries, addresses and culture, protected storage, seeding, providers, Sentry, and migration. |
| 3249–3396 | NOT_APPLICABLE | Benchmark transport, CLI, fixtures, approval, storage, and comparable run evidence. |
| 3419–3791 | NOT_APPLICABLE | Search, module and provider contracts, packaged runtime prompts, REST/SignalR behavior, and dedicated provisioning. |
| 3858–3917, 3985–4008 | NOT_APPLICABLE | Isolated IACore runtime, model sessions, and machine-wide operations. |
| 4029–4164, 4249–4279, 4361 | ALREADY_COVERED | Editor conventions, net10.0, nullable analysis, explicit imports, and IDE ignore rules already exist. [EditorConfig](../.editorconfig) · [Build properties](../Directory.Build.props) · [Git ignore](../.gitignore) |
| 4179–4233 | NOT_APPLICABLE | Benchmark MCP launch, allowlist, and start/resume settings. |
| 4294–4309 | NOT_APPLICABLE | The target uses package versions in each project and has no repository-specific NuGet source mapping. |
| 4346, 4391–4406 | NOT_APPLICABLE | IACore environment, certificate, and publish-settings artifact patterns have no target consumer. Credential protections remain in [SEC][security]. |
| 4376 | ADAPT_REQUIRED | The target uses `artifacts/` for local output. [Git ignore](../.gitignore) |

## Technical follow-ups

The [CI guide](../.github/workflows/README.md#controls) records implemented checks and their coverage. If a separate task needs a merge gate, verify the hosted branch rules and consider requiring the existing CI job. An automated Markdown link or instruction-scope check would require its own tooling approval under [GOV-004][gov] and evidence of a recurring need.

[gov]: engineering-guidelines.md#development-governance
[workflow]: engineering-guidelines.md#risk-based-workflow
[stop]: engineering-guidelines.md#blocked-actions
[plan]: engineering-guidelines.md#planning
[method]: engineering-guidelines.md#c-coding-standards
[using]: engineering-guidelines.md#global-usings
[nullable]: engineering-guidelines.md#nullable-and-default-values
[collections]: engineering-guidelines.md#collections-and-code-simplicity
[types]: engineering-guidelines.md#strong-typing-and-magic-values
[async]: engineering-guidelines.md#async-and-cancellation-management
[architecture]: engineering-guidelines.md#architecture-and-dependency-boundaries
[dto]: engineering-guidelines.md#data-contracts
[map]: engineering-guidelines.md#mapping
[config]: engineering-guidelines.md#configuration-hard-rules
[security]: engineering-guidelines.md#security-credentials-and-data
[structure]: engineering-guidelines.md#project-structure-and-folder-organization
[references]: engineering-guidelines.md#structural-changes-and-reference-integrity
[instructions]: engineering-guidelines.md#documentation-and-agent-instructions
[review]: engineering-guidelines.md#verification-and-review
