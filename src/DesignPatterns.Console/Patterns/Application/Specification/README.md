# Specification

## Pattern Overview

The shipping desk lists paid orders for one region. A specification names a condition and lets other queries reuse it.

**Category** [Application & Data](../README.md)

## Difficulty

🟡 **Intermediate**. Combine conditions and read the sets they match.

## Prerequisites

Know how a `Func<T, bool>` predicate and LINQ's `Where` filter a collection. Practice combining conditions with `&&` and `||` so you can follow rules that check payment status, destination region, or both. [Composition and encapsulation](../../../../../docs/LEARNING_GUIDE.md#composition-and-encapsulation)

## Intent

Compose named business conditions from smaller reusable rules.

## The Problem

A regional shipment report and a shipment queue both need to know which orders are paid. Copying that rule into each filter makes changes easy to miss.

## Real-World Analogy

A shipping clerk checks numbered criteria on a checklist. Two desks can share the same paid-order criterion and add different location criteria.

## Without the Pattern

Use a single inline predicate for one report. Repeating the same payment and region checks in other queries means each copy must be kept in sync.

## With the Pattern

ShippingSpecification wraps a typed condition for a ShippingOrder. Paid and ForRegion can be used alone or combined. And requires both conditions to pass. Or accepts either one. The example reuses Paid and ForRegion to produce a third list.

```csharp
var paid = ShippingSpecification.Paid;
var central = ShippingSpecification.ForRegion("Central");
var eligible = paid.And(central);
```

## UML Class Diagram

```mermaid
classDiagram
    ShippingSpecification ..> ShippingOrder : evaluates
    ShippingSpecification ..> ShippingSpecification : composes
    SpecificationExample ..> ShippingSpecification : filters
```

## File-by-File Explanation

| File | Responsibility |
| --- | --- |
| [SpecificationExample.cs](SpecificationExample.cs) | Prints the paid set, the regional set, and their intersection. |
| [ShippingSpecification.cs](ShippingSpecification.cs) | Defines the reusable rules and the And and Or operations. |
| [ShippingOrder.cs](ShippingOrder.cs) | Supplies an order identity, region, and payment status to a condition. |

## Step-by-Step Execution

Start with [SpecificationExample.cs](SpecificationExample.cs). Apply Paid and ForRegion to all three orders separately. Combine them with And and check why only order 101 is in both sets.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Specification
```

## Expected Output

```text
Scenario: Finding paid orders for a shipping region
Paid orders: 101, 103
Central orders: 101, 102
Paid central orders: 101
```

## Unit Tests Explained

The theory checks And and Or across the four truth combinations with case-insensitive region matching. A second test verifies the exact order selected from the set. [SpecificationTests.cs](../../../../../tests/DesignPatterns.Tests/Application/SpecificationTests.cs)

## When to Use

Compose specifications when the same business condition is used in several policies or queries.

## When Not to Use

Keep an inline predicate when the check is short and belongs to one query.

## Practical Exercise

Use Or for the paid and central rules, then predict why each resulting order appears.

## Related Patterns

[Strategy](../../Behavioral/Strategy/README.md) varies a whole algorithm. Specification answers whether a candidate satisfies a condition.

[Back to Application & Data](../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Learning guide](../../../../../docs/LEARNING_GUIDE.md)
