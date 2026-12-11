# Decorator

## Pattern Overview

A café adds milk and syrup to an espresso and calculates the resulting cost.

**Category** [Structural](../README.md)

## Difficulty

🟢 **Beginner**. Read a chain of wrappers from the innermost drink outward.

## Prerequisites

Know how one object can accept a constructor argument that implements the same interface as itself. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Adds coffee options by wrapping a drink through the same component interface.

## The Problem

Every combination of optional add-ons could need a subclass or an expanding list of conditionals.

## Real-World Analogy

Start with a coffee and add milk or syrup at the counter. Each extra contributes a label and a charge while passing along the drink already assembled.

## Without the Pattern

One function can assemble a drink with flags for a small fixed menu.

```csharp
decimal cost = 2.00m;
if (addMilk)
{
    cost += 0.50m;
}
if (addSyrup)
{
    cost += 0.40m;
}
```

## Why the Previous Solution Becomes a Problem

Flags can describe a small fixed menu. A single function gains another flag and branch for each add-on, and the function has to know the price and label for every possible option.

## With the Pattern

`Espresso`, `Milk`, and `Syrup` all implement `ICoffee`. The two add-ons wrap an existing `ICoffee`, extend its description, and add their respective charges.

```csharp
ICoffee drink = new Syrup(new Milk(new Espresso()));
var price = drink.Cost;
```

[Full runnable example](DecoratorExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class ICoffee {
        <<interface>>
        +string Description
        +decimal Cost
    }
    class Milk {
        +decimal Cost
    }
    class Syrup {
        +decimal Cost
    }
    ICoffee <|.. Espresso
    ICoffee <|.. Milk
    ICoffee <|.. Syrup
    Milk --> ICoffee : wraps
    Syrup --> ICoffee : wraps
```

## Pattern Participants

- [`ICoffee`](ICoffee.cs) is the contract for plain and decorated drinks.
- [`Espresso`](Espresso.cs) supplies the base behavior.
- [`Milk`](Milk.cs) adds milk and its price.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Decorator/
├── ICoffee.cs
├── Espresso.cs
├── Milk.cs
├── Syrup.cs
├── DecoratorExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`ICoffee.cs`](ICoffee.cs) | Component contract | Exposes `Description` and `Cost`. | Lets callers use the plain drink and a stack of add-ons identically. |
| [`Espresso.cs`](Espresso.cs) | Concrete component | Supplies the base label and price. | Provides the original behavior for wrappers to extend. |
| [`Milk.cs`](Milk.cs) | Concrete decorator | Delegates to the wrapped coffee and adds milk and its charge. | Makes milk a choice that can be composed at construction time. |
| [`Syrup.cs`](Syrup.cs) | Concrete decorator | Delegates to the wrapped coffee and adds syrup and its charge. | Shows that each option can wrap either the base drink or another option. |
| [`DecoratorExample.cs`](DecoratorExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`ICoffee.cs`](ICoffee.cs) and [`Espresso.cs`](Espresso.cs), then read the remaining roles in table order. Read [`DecoratorExample.cs`](DecoratorExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Decorator
```

1. The runner creates a plain `Espresso` and keeps its `ICoffee` reference for comparison.
2. It wraps the espresso in `Milk`, then wraps that composed drink in `Syrup`. Each wrapper delegates to the coffee inside it.
3. Asking the outer `Syrup` for `Description` and `Cost` combines all the inner results. The runner prints the plain drink and the configured drink.

## Expected Output

```text
Scenario: Coffee customization
Espresso: 2.00 EUR
Espresso + milk + syrup: 2.90 EUR
```

## Unit Tests Explained

[Open DecoratorTests.cs](../../../../../tests/DesignPatterns.Tests/Structural/DecoratorTests.cs) to see what the example guarantees.

- `StackedDecoratorsComposeDescriptionAndCost` checks that the nested descriptions and charges accumulate.
- `DecoratorsCanBeAppliedIndependently` checks that callers can choose an individual add-on without rebuilding the base drink.

## When to Use

Use this pattern when independent behaviors must be combined around individual objects.

## When Not to Use

Use straightforward pricing rules if options are fixed and there is no need to compose behavior.

## Advantages

Each add-on can be combined with any other component through the same interface.

## Disadvantages

Long wrapper chains obscure where behavior comes from. Order can affect the result.

## Real-World Use Cases

Stream compression and encryption, logging wrappers, and optional feature combinations.

## Common Beginner Mistakes

Forgetting to delegate to the wrapped object drops the underlying drink's price and description.

## Practical Exercise

Sketch an `ICoffee` add-on for cinnamon at €0.20. Predict the description and cost for a cinnamon espresso and for the same add-on wrapped around the existing milk-and-syrup chain.

## Related Patterns

- [Proxy](../../Structural/Proxy/README.md) uses a wrapper to control access to a subject.
- [Composite](../../Structural/Composite/README.md) applies a shared operation across a group of components.

## Summary

Build optional behavior from small wrappers that preserve the component contract.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Structural](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Strategy](../../Behavioral/Strategy/README.md) | [Proxy](../Proxy/README.md) |
