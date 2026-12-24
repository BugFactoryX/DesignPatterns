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

```csharp
var eligible = orders.Where(order => order.IsPaid &&
    string.Equals(order.Region, "Central", StringComparison.OrdinalIgnoreCase));
```

## With the Pattern

ShippingSpecification wraps a typed condition for a ShippingOrder. Paid and ForRegion can be used alone or combined. And requires both conditions to pass. Or accepts either one. The example reuses Paid and ForRegion to produce a third list. Construction requires a predicate and a region rule requires a region value. Composition validates both conditions before returning a reusable rule. Evaluation rejects a missing order before invoking the predicate.

```csharp
var paid = ShippingSpecification.Paid;
var central = ShippingSpecification.ForRegion("Central");
var eligible = paid.And(central);
```

[Full runnable example](SpecificationExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    ShippingSpecification ..> ShippingOrder : evaluates
    ShippingSpecification ..> ShippingSpecification : composes
    SpecificationExample ..> ShippingSpecification : filters
```

## File-by-File Explanation

The `Specification` folder contains the runner and its participating types. Start with [ShippingSpecification.cs](ShippingSpecification.cs) and follow the conditions through the example's three queries.

| File | Role and responsibility |
| --- | --- |
| [SpecificationExample.cs](SpecificationExample.cs) | Prints the paid set, the regional set, and their intersection. |
| [ShippingSpecification.cs](ShippingSpecification.cs) | Defines the reusable rules and the And and Or operations. |
| [ShippingOrder.cs](ShippingOrder.cs) | Supplies an order identity, region, and payment status to a condition. |

## Step-by-Step Execution

1. Apply Paid and ForRegion to all three orders separately.
2. Combine the two conditions with And.
3. Compare the three lists and check why only order 101 is in both sets.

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

The theory checks And and Or across the four truth combinations with case-insensitive region matching. Other cases verify the exact order selected from the set and rejection of missing predicates, regions, and composition operands before evaluation. A missing order leaves the predicate uncalled. [SpecificationTests.cs](../../../../../tests/DesignPatterns.Tests/Application/SpecificationTests.cs)

## Advantages and Disadvantages

Named conditions can be tested once and combined to answer several queries. Each composition adds an object and delegate call, and a database-backed query would need expressions its provider can translate.

## When to Use

Compose specifications when the same business condition is used in several policies or queries.

## When Not to Use

Keep an inline predicate when the check is short and belongs to one query.

## Real-World Use Cases

Order eligibility, promotion rules, and reusable filters for reporting or local workflows.

## Common Beginner Mistakes

Combining a missing condition can fail at evaluation time depending on short-circuiting. Construct and combine only valid specifications.

## Practical Exercise

Use Or for the paid and central rules, then predict why each resulting order appears.

## Related Patterns

[Strategy](../../Behavioral/Strategy/README.md) varies a whole algorithm. Specification answers whether a candidate satisfies a condition.

## Summary

Reuse the individual business conditions so callers can combine them without duplicating their definitions.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Application & Data](../README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Unit of Work](../UnitOfWork/README.md) | [CQRS](../CQRS/README.md) |
