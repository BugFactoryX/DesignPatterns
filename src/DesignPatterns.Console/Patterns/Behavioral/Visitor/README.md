# Visitor

## Overview

The same shopping cart feeds a price calculation and a fulfillment calculation.

## Category

[Behavioral](../README.md)

## Difficulty

**Advanced**. Follow dispatch from the item to the matching overload on the visitor.

## Intent

Adds cart calculations through double dispatch across distinct item types.

## Problem

More operations on a stable set of item types lead to repeated type switches or unrelated methods on each element.

## Without the Pattern

A price calculator can match each item type with a switch. Fulfillment and later operations would each need their own type checks.

```csharp
subtotal += item switch
{
    PhysicalProduct physical => physical.Price,
    DigitalProduct digital => decimal.Round(digital.Price * 0.90m, 2, MidpointRounding.AwayFromZero),
    _ => throw new ArgumentException("Unknown cart item.")
};
```

## Solution

Each item implements Accept and calls the visitor overload matching its concrete type. The concrete visitor determines the operation. Together those two method calls provide double dispatch.

## UML Class Diagram

```mermaid
classDiagram
    class ICartItem {
        <<interface>>
        +Accept(ICartVisitor visitor)
    }
    class ICartVisitor {
        <<interface>>
        +Visit(PhysicalProduct product)
        +Visit(DigitalProduct product)
    }
    ICartItem <|.. PhysicalProduct
    ICartItem <|.. DigitalProduct
    ICartVisitor <|.. CartTotalVisitor
    ICartVisitor <|.. FulfillmentVisitor
    PhysicalProduct ..> ICartVisitor : accepts
    DigitalProduct ..> ICartVisitor : accepts
    ICartVisitor ..> PhysicalProduct : overload
    ICartVisitor ..> DigitalProduct : overload
```

## Pattern Participants

- [`ICartItem`](ICartItem.cs) defines the element entry point.
- [`PhysicalProduct`](PhysicalProduct.cs) dispatches to the physical overload.
- [`DigitalProduct`](DigitalProduct.cs) dispatches to the digital overload.
- [`ICartVisitor`](ICartVisitor.cs) declares an entry point for each item type.
- [`CartTotalVisitor`](CartTotalVisitor.cs) calculates the price with a digital discount.
- [`FulfillmentVisitor`](FulfillmentVisitor.cs) tracks shipping weight and downloads.
- [`VisitorExample`](VisitorExample.cs) creates and runs the scenario.

## Folder Structure

```text
Visitor/
├── ICartItem.cs
├── ICartVisitor.cs
├── PhysicalProduct.cs
├── DigitalProduct.cs
├── CartTotalVisitor.cs
├── FulfillmentVisitor.cs
├── VisitorExample.cs
└── README.md
```

## Implementation

Use fresh visitors for each calculation. The traversal supplies each item, which selects the correct overload.

```csharp
var visitor = new CartTotalVisitor();
foreach (var item in cart)
{
    item.Accept(visitor);
}
var subtotal = visitor.Total;
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Visitor
```

## Expected Output

```text
Scenario: Shopping cart calculations
Cart total with digital discount: 63.00 EUR
Shipping weight: 1.2 kg
Downloads: 1
```

## When to Use

Use Visitor when element types are stable and new operations on them are added frequently.

## When Not to Use

Use direct methods or a small switch if there are few operations or element types change frequently.

## Advantages

A new calculation can be added as a visitor while cart items keep their existing code.

## Disadvantages

Adding a new element type changes the visitor contract and every visitor implementation.

## Real-World Use Cases

Cart calculations, syntax tree analysis, and reports over a stable domain hierarchy.

## Common Mistakes

Dispatching Visit from a variable typed only as ICartItem loses knowledge of the concrete element. Accept is where the concrete type is known.

## Related Patterns

- [Composite](../../Structural/Composite/README.md) often supplies the element tree a visitor processes.
- [Iterator](../../Behavioral/Iterator/README.md) can traverse elements independently of the visitor operation.

## Summary

Let the item choose the overload and let the visitor own the operation.
