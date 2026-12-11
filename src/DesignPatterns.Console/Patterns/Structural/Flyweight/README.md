# Flyweight

## Overview

Two oak trees occupy different positions and reference the same immutable oak type.

## Category

[Structural](../README.md)

## Difficulty

**Intermediate**. Separate shareable intrinsic state from per-object extrinsic state.

## Intent

Shares immutable tree types while each tree stores its own position.

## Problem

Thousands of tree placements can repeat the same species metadata and rendering attributes.

## Without the Pattern

Each placement can own its own type object. Equal values then occupy separate instances.

```csharp
var left = new Tree(1, 2, new TreeType("Oak", "green"));
var right = new Tree(4, 6, new TreeType("Oak", "green"));
```

## Solution

TreeTypeFactory interns TreeType instances by the complete species and color key. A private value key identifies the shared type in the dictionary, so planting repeated trees can reuse the existing object directly. Each Tree keeps its coordinates and a reference to the shared intrinsic state.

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
- [`FlyweightExample`](FlyweightExample.cs) creates and runs the scenario.

## Folder Structure

```text
Flyweight/
├── TreeType.cs
├── Tree.cs
├── TreeTypeFactory.cs
├── FlyweightExample.cs
└── README.md
```

## Implementation

Ask one factory for the shared type of each tree as it is placed.

```csharp
var types = new TreeTypeFactory();
var left = new Tree(1, 2, types.GetTreeType("Oak", "green"));
var right = new Tree(4, 6, types.GetTreeType("Oak", "green"));
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Flyweight
```

## Expected Output

```text
Scenario: Shared tree types in a forest
Oak at (1, 2), green
Oak at (4, 6), green
Pine at (8, 3), dark green
Oaks share a type: True
```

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

## Common Mistakes

Putting position in the shared type makes each cache key unique or makes independent trees interfere with one another.

## Related Patterns

- [Singleton](../../Creational/Singleton/README.md) enforces one instance for a type. A flyweight pool can hold many keyed instances.
- [Composite](../../Structural/Composite/README.md) can organize placements into a spatial tree.

## Summary

Share immutable intrinsic state and keep position local to each placement.
