# Pattern lessons

Each pattern folder has a runnable example, the C# types it works with, and a lesson about the design. The runner implements [IPatternExample](../Common/IPatternExample.cs), which is how the console finds the example's metadata and executes it.

## Classic design patterns

| Category | Start here |
| --- | --- |
| [Creational](Creational/README.md) | Use [Builder](Creational/Builder/README.md) to choose the parts of a computer in steps. |
| [Structural](Structural/README.md) | Use [Facade](Structural/Facade/README.md) to start several home theater devices with one call. |
| [Behavioral](Behavioral/README.md) | Use [Strategy](Behavioral/Strategy/README.md) to switch fee calculations in one checkout. |

## Modern design patterns

| Category | Start here |
| --- | --- |
| [Application & Data](Application/README.md) | Use [Simple Factory](Application/SimpleFactory/README.md) to put receipt formatter selection in one place. |
| [Resilience](Resilience/README.md) | Use [Retry](Resilience/Retry/README.md) to recover a stock lookup after a transient fault. |
| [Integration](Integration/README.md) | Use [Publisher-Subscriber](Integration/PublisherSubscriber/README.md) to route events by topic. |

Run the example first. Open its runner and follow one call into the participant types. Then use **Unit Tests Explained** and **Practical Exercise** in the lesson to check what you learned.

[Full index](../../../docs/PATTERN_INDEX.md) · [Learning order](../../../docs/LEARNING_GUIDE.md#suggested-lesson-order) · [Console project](../README.md)
