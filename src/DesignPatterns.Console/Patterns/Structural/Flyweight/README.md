# Flyweight

## Pattern Overview

Two oak trees occupy different positions and reference the same immutable oak type.

**Category** [Structural](../README.md)

## Difficulty

🟡 **Intermediate**. Separate shareable intrinsic state from per-object extrinsic state.

## Prerequisites

Know the difference between an individual object and the shared object it references. An immutable value keeps its fields after construction. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#classes-and-objects).

## Intent

Shares immutable tree types while each tree stores its own position.

## The Problem

Thousands of tree placements can repeat the same species metadata and rendering attributes.

## Real-World Analogy

A park map prints one legend for all oak trees. Each oak marker carries its own position, while its species and color can be read from the same legend entry.

## Without the Pattern

Each placement can own its own type object.

```csharp
var left = new Tree(1, 2, new TreeType("Oak", "green"));
var right = new Tree(4, 6, new TreeType("Oak", "green"));
```

## Why the Previous Solution Becomes a Problem

Giving each tree an independent type is easy at small scale. With many placements, identical species and color objects are multiplied even though each placement still needs its own coordinates.

## With the Pattern

`TreeType` is the shareable data. Each `Tree` holds coordinates and a type reference. `TreeTypeFactory` caches one type per species-and-color key.

```csharp
var types = new TreeTypeFactory();
var left = new Tree(1, 2, types.GetTreeType("Oak", "green"));
var right = new Tree(4, 6, types.GetTreeType("Oak", "green"));
```

[Full runnable example](FlyweightExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class TreeType {
        +string Species
        +string Color
    }
    class Tree {
        +int X
        +int Y
    }
    class TreeTypeFactory {
        +GetTreeType(string species, string color) TreeType
    }
    Tree --> TreeType : shares
    TreeTypeFactory o-- TreeType : caches
```

## Pattern Participants

- [`TreeType`](TreeType.cs) stores immutable data that many placements can share.
- [`Tree`](Tree.cs) stores position separately and holds a type reference.
- [`TreeTypeFactory`](TreeTypeFactory.cs) finds or creates a type for the complete intrinsic key.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Flyweight/
├── TreeType.cs
├── Tree.cs
├── TreeTypeFactory.cs
├── FlyweightExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`TreeType.cs`](TreeType.cs) | Flyweight | Stores species and color as immutable shared data. | Keeps repeated metadata out of individual placements. |
| [`Tree.cs`](Tree.cs) | Context | Stores coordinates alongside a reference to its `TreeType`. | Keeps position-specific state separate from shared data. |
| [`TreeTypeFactory.cs`](TreeTypeFactory.cs) | Flyweight factory | Looks up or creates a type using species and color together. | Reuses the existing object for identical keys. |
| [`FlyweightExample.cs`](FlyweightExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`TreeType.cs`](TreeType.cs) and [`Tree.cs`](Tree.cs), then read the remaining roles in table order. Read [`FlyweightExample.cs`](FlyweightExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Flyweight
```

1. The runner creates a `TreeTypeFactory` and asks for the green oak type for two positions.
2. The second lookup reuses the cached object. A dark-green pine has a different key and gets its own type.
3. The runner prints the position and shared attributes for each tree. `ReferenceEquals()` shows that the two oaks point to one type.

## Expected Output

```text
Scenario: Shared tree types in a forest
Oak at (1, 2), green
Oak at (4, 6), green
Pine at (8, 3), dark green
Oaks share a type: True
```

## Unit Tests Explained

[Open FlyweightTests.cs](../../../../../tests/DesignPatterns.Tests/Structural/FlyweightTests.cs) to see what the example guarantees.

- `SameIntrinsicStateReusesOneObjectAcrossPositions` checks the shared type reference for separate placements.
- `ColorParticipatesInTheSharedTypeKey` verifies that the same species can have separate types when its colors differ.

## When to Use

Use Flyweight for many objects that share significant immutable data.

## When Not to Use

Store the values directly if the collection is small or each object has unique state.

## Advantages

Identical intrinsic data uses one object across many placements.

## Disadvantages

The factory adds lookups and retains cached entries for its lifetime. Concurrent callers would need a synchronized cache.

## Real-World Use Cases

Map feature styles, game-world foliage, and glyph metadata.

## Common Beginner Mistakes

Putting position in the shared type makes each cache key unique or makes independent trees interfere with one another.

## Practical Exercise

Plan three new tree placements: two identical green oaks and one red oak. Predict how many type objects a fresh factory would create and which placements would share a reference.

## Related Patterns

- [Singleton](../../Creational/Singleton/README.md) enforces one instance for a type. A flyweight pool can hold many keyed instances.
- [Composite](../../Structural/Composite/README.md) can organize placements into a spatial tree.

## Summary

Share immutable intrinsic state and keep position local to each placement.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Structural](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Bridge](../Bridge/README.md) | [Iterator](../../Behavioral/Iterator/README.md) |
