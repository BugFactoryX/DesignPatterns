# DesignPatterns test project

The project groups pattern tests the same way as the source. It also checks the menu and CLI in their own fixtures.

| Area | Behavior it checks |
| --- | --- |
| [Creational](Creational/README.md) | Construction, matching factories, independent copies, and shared identity. |
| [Structural](Structural/README.md) | Delegation, wrappers, tree totals, and shared data. |
| [Behavioral](Behavioral/README.md) | Routing, state changes, replaceable algorithms, and notification order. |
| [Application & Data](Application/README.md) | Creation choices, expected outcomes, commit boundaries, queries, and cache invalidation. |
| [Resilience](Resilience/README.md) | Retry scheduling and attempt limits, circuit cooldown and re-entry, timeout deadlines and cancellation, and bulkhead capacity and slot reuse. |
| [Integration](Integration/README.md) | Topic routing and subscriptions, outbox commits and redelivery, inbox deduplication and retry, and saga compensation order and outcomes. |
| [Common](Common/README.md) | Catalog consistency, registration validation, and lookup. |
| [Presentation](Presentation/README.md) | CLI results, runner output, failure handling, packaged guides, and menu navigation. |
| [GlobalUsings.cs](GlobalUsings.cs) | Imports the type namespaces and xUnit for this project. |

Read [StrategyTests.cs](Behavioral/StrategyTests.cs) to see how a test changes a dependency and observes the result. Then read [ProxyTests.cs](Structural/ProxyTests.cs) to see how a load count proves that an object is created only when needed.

[Run the tests](../../docs/GETTING_STARTED.md#run-the-tests) · [Console project](../../src/DesignPatterns.Console/README.md)
