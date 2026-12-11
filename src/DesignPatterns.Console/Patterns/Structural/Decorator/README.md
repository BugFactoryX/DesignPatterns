# Decorator

## Overview

A café adds milk and syrup to an espresso and calculates the resulting cost.

## Category

[Structural](../README.md)

## Difficulty

**Beginner**. Read a chain of wrappers from the innermost drink outward.

## Intent

Adds coffee options by wrapping a drink through the same component interface.

## Problem

Every combination of optional add-ons could need a subclass or an expanding list of conditionals.

## Without the Pattern

One function can assemble a drink with flags for a small fixed menu. Every new add-on changes that function and its calling convention.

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

## Solution

Each add-on implements ICoffee and wraps an ICoffee instance. It delegates to the inner drink, then contributes its own description and cost.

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
- [`Syrup`](Syrup.cs) adds syrup and its price.
- [`DecoratorExample`](DecoratorExample.cs) creates and runs the scenario.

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

## Implementation

Construct a chain of add-ons with the base drink inside. The caller treats the composed object as an ICoffee.

```csharp
ICoffee drink = new Syrup(new Milk(new Espresso()));
var price = drink.Cost;
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Decorator
```

## Expected Output

```text
Scenario: Coffee customization
Espresso: 2.00 EUR
Espresso + milk + syrup: 2.90 EUR
```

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

## Common Mistakes

Forgetting to delegate to the wrapped object drops the underlying drink's price and description.

## Related Patterns

- [Proxy](../../Structural/Proxy/README.md) uses a wrapper to control access to a subject.
- [Composite](../../Structural/Composite/README.md) applies a shared operation across a group of components.

## Summary

Build optional behavior from small wrappers that preserve the component contract.
