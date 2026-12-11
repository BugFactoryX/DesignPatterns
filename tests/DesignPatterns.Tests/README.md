# DesignPatterns test project

The project groups pattern tests the same way as the source. It also checks the menu and CLI in their own fixtures.

| Area | Behavior it checks |
| --- | --- |
| [Creational](Creational/README.md) | Construction, matching factories, independent copies, and shared identity. |
| [Structural](Structural/README.md) | Delegation, wrappers, tree totals, and shared data. |
| [Behavioral](Behavioral/README.md) | Routing, state changes, replaceable algorithms, and notification order. |
| [Application & Data](Application/README.md) | Creation choices, expected outcomes, commit boundaries, queries, and cache invalidation. |
| [Resilience](Resilience/README.md) | Bounded retries, cooldown, and controlled recovery. |
| [Integration](Integration/README.md) | Topic-based event delivery and subscription changes. |
| [Common](Common/README.md) | Catalog consistency, command results, and how learners move through the menu. |
| [GlobalUsings.cs](GlobalUsings.cs) | Imports the type namespaces and xUnit for this project. |

Read [StrategyTests.cs](Behavioral/StrategyTests.cs) to see how a test changes a dependency and observes the result. Then read [ProxyTests.cs](Structural/ProxyTests.cs) to see how a load count proves that an object is created only when needed.

[Run the tests](../../docs/GETTING_STARTED.md#run-the-tests) · [Console project](../../src/DesignPatterns.Console/README.md)
