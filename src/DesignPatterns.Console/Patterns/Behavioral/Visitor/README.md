# Visitor

## Pattern Overview

The same shopping cart feeds a price calculation and a fulfillment calculation.

**Category** [Behavioral](../README.md)

## Difficulty

🔴 **Advanced**. Follow dispatch from the item to the matching overload on the visitor.

## Prerequisites

Know what an overloaded method is. Iterator and Strategy are helpful before following the two calls that select a visitor operation. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Adds cart calculations through double dispatch across distinct item types.

## The Problem

More operations on a stable set of item types lead to repeated type switches or unrelated methods on each element.

## Real-World Analogy

A clerk processes a mixed shopping cart twice. One pass totals prices with different rules for downloadable goods, and a second pass counts shipments and downloads. The items stay the same while the purpose of the pass changes.

## Without the Pattern

A price calculator can match each item type with a switch.

```csharp
subtotal += item switch
{
    PhysicalProduct physical => physical.Price,
    DigitalProduct digital => decimal.Round(digital.Price * 0.90m, 2, MidpointRounding.AwayFromZero),
    _ => throw new ArgumentException("Unknown cart item.")
};
```

## Why the Previous Solution Becomes a Problem

A type switch is straightforward for one calculation. Adding fulfillment and other operations repeats the type decisions in each operation. Missing a type in one switch can yield behavior inconsistent with another.

## With the Pattern

Each cart item implements `Accept()` and calls the visitor overload for its own concrete type. Separate visitor objects own pricing and fulfillment, while the runner controls traversal.

```csharp
ICartItem[] cart = [new PhysicalProduct(45m, 1.2m), new DigitalProduct(20m)];
var visitor = new CartTotalVisitor();
foreach (var item in cart)
{
    item.Accept(visitor);
}
var subtotal = visitor.Total;
```

[Full runnable example](VisitorExample.cs)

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

The runnable example connects the roles for this scenario. The file table covers every participating source file.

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

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`ICartItem.cs`](ICartItem.cs) | Element contract | Declares `Accept(ICartVisitor)`. | Gives the traversal one way to invoke a visit. |
| [`PhysicalProduct.cs`](PhysicalProduct.cs) | Concrete element | Stores price and weight and calls the physical visitor overload. | Makes physical product data available to operations that use it. |
| [`DigitalProduct.cs`](DigitalProduct.cs) | Concrete element | Stores a price and calls the digital visitor overload. | Selects the visit intended for a downloadable product. |
| [`ICartVisitor.cs`](ICartVisitor.cs) | Visitor contract | Declares one `Visit()` overload per item type. | Defines the operations every new visitor provides for the current item family. |
| [`CartTotalVisitor.cs`](CartTotalVisitor.cs) | Concrete visitor | Accumulates full physical prices and discounted digital prices. | Keeps pricing policy out of the item types. |
| [`FulfillmentVisitor.cs`](FulfillmentVisitor.cs) | Concrete visitor | Accumulates shipping weight and counts downloads. | Adds a second operation over the same types. |
| [`VisitorExample.cs`](VisitorExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`ICartItem.cs`](ICartItem.cs) and [`PhysicalProduct.cs`](PhysicalProduct.cs), then read the remaining roles in table order. Read [`VisitorExample.cs`](VisitorExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Visitor
```

1. The runner builds a cart with one physical and one digital product, then creates a `CartTotalVisitor` and a `FulfillmentVisitor`.
2. It calls `Accept()` with each visitor for each item. The concrete product's `Accept()` selects `Visit(PhysicalProduct)` or `Visit(DigitalProduct)`.
3. The total visitor applies the digital discount. The fulfillment visitor adds the physical weight and counts the download. The runner prints the three results.

One pass over a physical item illustrates the two calls in a visit.

```mermaid
sequenceDiagram
    participant Example as VisitorExample
    participant Product as PhysicalProduct
    participant Total as CartTotalVisitor
    participant Fulfillment as FulfillmentVisitor
    Example->>Product: Accept(total)
    Product->>Total: Visit(PhysicalProduct)
    Example->>Product: Accept(fulfillment)
    Product->>Fulfillment: Visit(PhysicalProduct)
```

## Expected Output

```text
Scenario: Shopping cart calculations
Cart total with digital discount: 63.00 EUR
Shipping weight: 1.2 kg
Downloads: 1
```

## Unit Tests Explained

[Open VisitorTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/VisitorTests.cs) to see what the example guarantees.

- `TotalVisitorAppliesADigitalDiscountAndFullPhysicalPrice` checks pricing for both product types.
- `FulfillmentVisitorUsesTheItemTypeToPickTheCalculation` verifies that the physical item contributes weight and the digital item contributes a download.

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

## Common Beginner Mistakes

Dispatching Visit from a variable typed only as ICartItem loses knowledge of the concrete element. Accept is where the concrete type is known.

## Practical Exercise

Sketch an `ICartVisitor` that counts physical and digital items separately. Predict the two counters for the existing cart, and identify the existing item files that would need no edits.

## Related Patterns

- [Composite](../../Structural/Composite/README.md) often supplies the element tree a visitor processes.
- [Iterator](../../Behavioral/Iterator/README.md) can traverse elements independently of the visitor operation.

## Summary

Let the item choose the overload and let the visitor own the operation.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Interpreter](../Interpreter/README.md) | [Review the pattern comparisons](../../../../../docs/PATTERN_COMPARISON.md) |
