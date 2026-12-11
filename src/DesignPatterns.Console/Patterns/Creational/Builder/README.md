# Builder

## Pattern Overview

Configure an office computer with defaults and a workstation with selected upgrades.

**Category** [Creational](../README.md)

## Difficulty

🟢 **Beginner**. Read a chain of settings and the resulting immutable value.

## Prerequisites

Know how to create an object and read its properties. The example uses method chaining, where each configuration method returns the same builder. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#classes-and-objects).

## Intent

Assembles a configurable computer through named construction steps.

## The Problem

A long constructor makes adjacent numbers and booleans easy to swap. Callers also end up repeating the same optional defaults.

## Real-World Analogy

An online computer configurator lets you choose a processor, memory, storage, and a graphics option one step at a time. Completing the order gives you a specification for the machine you configured.

## Without the Pattern

Direct construction is short when the values are obvious.

```csharp
var workstation = new Computer("Workstation CPU", 32, 1024, true);
```

## Why the Previous Solution Becomes a Problem

The direct constructor is compact. When callers face several numbers and a Boolean, the meaning of each argument is easy to miss. If defaults are useful, callers must repeat them or choose between additional constructors.

## With the Pattern

The builder holds adjustable settings. A call to `Build()` returns a separate `Computer` record that contains the choices made so far.

```csharp
var computer = new ComputerBuilder("Workstation CPU")
    .WithMemory(32)
    .WithStorage(1024)
    .WithDedicatedGraphics()
    .Build();
```

[Full runnable example](BuilderExample.cs)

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

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Builder/
├── Computer.cs
├── ComputerBuilder.cs
├── BuilderExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`Computer.cs`](Computer.cs) | Product | Stores processor, memory, storage, and graphics in a record. | Gives the caller a completed configuration. |
| [`ComputerBuilder.cs`](ComputerBuilder.cs) | Builder | Applies defaults, validates options, and returns a `Computer`. | Makes construction steps readable and keeps unfinished choices separate. |
| [`BuilderExample.cs`](BuilderExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`Computer.cs`](Computer.cs) and [`ComputerBuilder.cs`](ComputerBuilder.cs). Read [`BuilderExample.cs`](BuilderExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Builder
```

1. The runner creates a builder for the office CPU and calls `Build()` with its default options.
2. A second builder selects 32 GB of memory, 1024 GB of storage, and dedicated graphics by calling the named configuration methods.
3. `Build()` creates the workstation record from those settings. The runner reads both records and prints a side-by-side comparison.

## Expected Output

```text
Scenario: Computer configuration
Office CPU: 8 GB RAM, 256 GB storage, integrated graphics
Workstation CPU: 32 GB RAM, 1024 GB storage, dedicated graphics
```

## Unit Tests Explained

[Open BuilderTests.cs](../../../../../tests/DesignPatterns.Tests/Creational/BuilderTests.cs) to see what the example guarantees.

- `BuildCombinesTheSelectedParts` checks that the built computer contains all selected options.
- `BuildKeepsAnEarlierConfigurationAfterTheBuilderChanges` checks that a product keeps its values if the builder is reused.
- `MemoryMustBePositive` checks that invalid memory is rejected during configuration.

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

## Common Beginner Mistakes

Returning mutable builder state from Build causes an existing product to change when the builder is reused.

## Practical Exercise

Use the existing methods to sketch a lightweight computer with 16 GB of RAM and 512 GB of storage. Predict the output for its graphics setting if you skip `WithDedicatedGraphics()`.

## Related Patterns

- [Factory Method](../../Creational/FactoryMethod/README.md) chooses a product for an inherited workflow at a single step.
- [Prototype](../../Creational/Prototype/README.md) starts from an already configured instance.

## Summary

Make each meaningful construction step visible and return a finished product.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Creational](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Start of the learning path](../../../../../README.md#learning-path) | [Prototype](../Prototype/README.md) |
