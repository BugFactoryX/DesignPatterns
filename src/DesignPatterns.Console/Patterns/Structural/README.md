# Structural Patterns

Structural patterns determine how classes and objects fit together. They solve interface mismatches, independent variation, recursive aggregation, conditional composition, access control, and memory sharing.

| Pattern | Difficulty | What the example demonstrates |
|---|---|---|
| [Adapter](Adapter/README.md) | Beginner | Translates a payment contract into the interface of a legacy provider. |
| [Bridge](Bridge/README.md) | Intermediate | Lets remote controls and devices vary independently through a shared device contract. |
| [Composite](Composite/README.md) | Intermediate | Treats files and directories uniformly in a recursive hierarchy. |
| [Decorator](Decorator/README.md) | Beginner | Adds coffee options by wrapping a drink through the same component interface. |
| [Facade](Facade/README.md) | Beginner | Coordinates home theater devices through a small task-oriented interface. |
| [Flyweight](Flyweight/README.md) | Intermediate | Shares immutable tree types while each tree stores its own position. |
| [Proxy](Proxy/README.md) | Beginner | Uses an image stand-in to defer loading until the first display. |

## How the patterns differ

Adapter translates an interface. Facade combines subsystem operations for a common task. Decorator adds optional behavior around an object. Proxy uses a similar shape to regulate access and loading. Composite handles a tree and Flyweight shares repeated intrinsic state.

## Suggested learning order

Read Adapter and Facade first, then compare Decorator and Proxy. Continue with Composite and Flyweight, and finish with Bridge to practice identifying independent variation points.

Each folder owns its domain types and runner. The domain types have no dependencies on other patterns or the console. The runner implements the [common example contract](../../Common/IPatternExample.cs). Follow the [pattern template](../../../../docs/PATTERN_TEMPLATE.md) when extending a guide.

Continue with the [pattern comparisons](../../../../docs/PATTERN_COMPARISON.md) or go back to the [pattern library](../README.md).
