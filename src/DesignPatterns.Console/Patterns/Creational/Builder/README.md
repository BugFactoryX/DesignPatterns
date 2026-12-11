# Builder

## Overview

Configure an office computer with defaults and a workstation with selected upgrades.

## Category

[Creational](../README.md)

## Difficulty

**Beginner**. Read a chain of settings and the resulting immutable value.

## Intent

Assembles a configurable computer through named construction steps.

## Problem

A long constructor makes adjacent numbers and booleans easy to swap. Callers also end up repeating the same optional defaults.

## Without the Pattern

Direct construction is short when the values are obvious. The meaning of the positional arguments gets harder to read at each call site.

```csharp
var workstation = new Computer("Workstation CPU", 32, 1024, true);
```

## Solution

ComputerBuilder holds configuration while the caller selects parts. Build takes a snapshot of those choices in an immutable Computer.

## UML Class Diagram

```mermaid
classDiagram
    class Computer {
        +string Processor
        +int MemoryGb
        +int StorageGb
        +bool HasDedicatedGraphics
    }
    class ComputerBuilder {
        +WithMemory(int memoryGb) ComputerBuilder
        +WithStorage(int storageGb) ComputerBuilder
        +WithDedicatedGraphics() ComputerBuilder
        +Build() Computer
    }
    ComputerBuilder ..> Computer : creates
```

## Pattern Participants

- [`ComputerBuilder`](ComputerBuilder.cs) stores defaults and validates configurable capacities.
- [`Computer`](Computer.cs) is the finished configuration.
- [`BuilderExample`](BuilderExample.cs) creates and runs the scenario.

## Folder Structure

```text
Builder/
├── Computer.cs
├── ComputerBuilder.cs
├── BuilderExample.cs
└── README.md
```

## Implementation

The names of the construction steps show what each value controls. The builder remains usable after a product has been built.

```csharp
var computer = new ComputerBuilder("Workstation CPU")
    .WithMemory(32)
    .WithStorage(1024)
    .WithDedicatedGraphics()
    .Build();
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Builder
```

## Expected Output

```text
Scenario: Computer configuration
Office CPU: 8 GB RAM, 256 GB storage, integrated graphics
Workstation CPU: 32 GB RAM, 1024 GB storage, dedicated graphics
```

## When to Use

Use a builder for construction with several optional settings, meaningful defaults, or steps with validation.

## When Not to Use

Use a named-argument constructor or an object initializer for a few independent settings.

## Advantages

Construction reads like the intended configuration, and defaults stay in one place.

## Disadvantages

The builder adds a mutable type and a second representation of the product's values.

## Real-World Use Cases

Computer configurations, query construction, and configurable HTTP request objects.

## Common Mistakes

Returning mutable builder state from Build causes an existing product to change when the builder is reused.

## Related Patterns

- [Factory Method](../../Creational/FactoryMethod/README.md) chooses a product for an inherited workflow at a single step.
- [Prototype](../../Creational/Prototype/README.md) starts from an already configured instance.

## Summary

Make each meaningful construction step visible and return a finished product.
