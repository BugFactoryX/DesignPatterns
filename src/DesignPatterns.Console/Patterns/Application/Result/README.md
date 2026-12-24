# Result

## Pattern Overview

Placing an order can succeed or be rejected by a business rule. The caller receives the accepted quantity or the reason for rejection.

**Category** [Application & Data](../README.md)

## Difficulty

🟢 **Beginner**. Read a typed outcome and an optional value.

## Prerequisites

Be comfortable returning an object from a method and reading nullable value types and enums. In this example, accepting a quantity and rejecting an order for a business reason are both expected outcomes that the caller can handle. [Classes and objects](../../../../../docs/LEARNING_GUIDE.md#classes-and-objects)

## Intent

Represent expected outcomes as data the caller can respond to.

## The Problem

An order screen must distinguish an invalid quantity from an order that exceeds available stock. It needs a reason it can map to a useful message.

## Real-World Analogy

A ticket counter either hands you the requested tickets or tells you why the order could not be fulfilled.

## Without the Pattern

A Boolean can record whether the order went through. As rejection reasons grow, callers need extra state or duplicated checks to tell the customer what happened.

```csharp
if (quantity <= 0 || quantity > availableUnits)
{
    return false;
}

availableUnits -= quantity;
return true;
```

## With the Pattern

OrderStock validates before changing inventory and returns an OrderPlacementResult. It can contain an accepted quantity or an OrderRejection. The runner decides which text to show. Use such results for expected business rejections. Unexpected faults, such as a failure to load real inventory data, can still propagate as exceptions.

```csharp
var stock = new OrderStock(5);
var result = stock.PlaceOrder(2);
```

[Full runnable example](ResultExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    OrderStock ..> OrderPlacementResult : returns
    OrderPlacementResult --> OrderRejection : optional reason
    ResultExample ..> OrderStock : places orders
    ResultExample ..> OrderPlacementResult : reads
```

## File-by-File Explanation

The `Result` folder contains the runner and its participating types. Start with [OrderPlacementResult.cs](OrderPlacementResult.cs) and follow the accepted and rejected outcomes back to OrderStock.

| File | Role and responsibility |
| --- | --- |
| [ResultExample.cs](ResultExample.cs) | Runs a valid order and two rejected orders and translates their reasons into console text. |
| [OrderStock.cs](OrderStock.cs) | Checks quantities and updates inventory only on acceptance. |
| [OrderPlacementResult.cs](OrderPlacementResult.cs) | Keeps the accepted quantity and the rejection reason mutually exclusive. |
| [OrderRejection.cs](OrderRejection.cs) | Names the expected business failures. |

## Step-by-Step Execution

1. Start with five units and place an order for two.
2. Try zero and then four units. Inspect the different rejection reasons.
3. Check that the stock still contains three units.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Result
```

## Expected Output

```text
Scenario: Placing an order with limited stock
Accepted 2 unit(s).
Rejected 0 unit(s): quantity must be positive.
Rejected 4 unit(s): insufficient stock.
Stock remaining: 3
```

## Unit Tests Explained

The accepted outcome contains its quantity and consumes stock. Nonpositive and oversized requests return their specific reasons and leave stock unchanged. [ResultTests.cs](../../../../../tests/DesignPatterns.Tests/Application/ResultTests.cs)

## Advantages and Disadvantages

A typed outcome gives callers a reason they can handle without repeating stock rules. Callers must inspect the outcome and an expanded rejection set may require new presentation messages.

## When to Use

Return a result when the caller can take different actions for several expected outcomes.

## When Not to Use

Return the value directly when the operation has one successful outcome and the caller has no business rejection to handle.

## Real-World Use Cases

Booking availability checks, voucher redemption, and order validation with several expected rejection reasons.

## Common Beginner Mistakes

Returning success before checking every business constraint can leave stock changed after a rejection. Validate before applying the accepted change.

## Practical Exercise

Add a per-order limit. Give its rejection a typed reason and verify that a rejected order leaves the stock unchanged.

## Related Patterns

[State](../../Behavioral/State/README.md) shows how the current lifecycle state can determine which operations are allowed.

## Summary

Keep business rejections typed and ensure they leave the inventory unchanged.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Application & Data](../README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Simple Factory](../SimpleFactory/README.md) | [Repository](../Repository/README.md) |
