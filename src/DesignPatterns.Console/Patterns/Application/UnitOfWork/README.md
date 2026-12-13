# Unit of Work

## Pattern Overview

An order registration consumes inventory. The demonstration stages related changes and publishes a new in-memory snapshot after validating the whole batch.

**Category** [Application & Data](../README.md)

## Difficulty

🟡 **Intermediate**. Trace what becomes visible at the commit boundary.

## Prerequisites

Be comfortable with `List<T>` and records when reading the pending orders and the store snapshot. Read Repository first to see how individual saves work, then follow how this lesson stages orders and commits them as a batch or discards pending work. [Repository](../Repository/README.md) · [Composition and encapsulation](../../../../../docs/LEARNING_GUIDE.md#composition-and-encapsulation)

## Intent

Commit connected orders and stock changes as one unit.

## The Problem

Saving an order and deducting its stock separately can leave a recorded order without the corresponding inventory change if part of the batch fails.

## Real-World Analogy

A draft order form can contain several lines. The store validates the whole form before making the order visible in its records.

## Without the Pattern

Add each order and subtract its stock straight away. If a later order exceeds remaining inventory, the earlier modifications have already become visible.

## With the Pattern

OrderUnitOfWork collects pending orders. OrderStore evaluates them against a copy of the current list and stock count, then replaces its state in one step after validation. If validation fails, the original state remains visible. Rollback clears the pending list. This single-process example uses memory and has no durability guarantee.

```csharp
var store = new OrderStore(10);
var work = new OrderUnitOfWork(store);
work.Stage(new StockOrder(101, 3));
var committed = work.Commit();
```

## UML Class Diagram

```mermaid
classDiagram
    OrderUnitOfWork --> OrderStore : commits pending orders
    OrderUnitOfWork o-- StockOrder : stages
    OrderStore o-- StockOrder : records
    UnitOfWorkExample ..> OrderUnitOfWork : drives
```

## File-by-File Explanation

| File | Responsibility |
| --- | --- |
| [UnitOfWorkExample.cs](UnitOfWorkExample.cs) | Shows state before commit, after commit, and after a rejected batch is rolled back. |
| [OrderUnitOfWork.cs](OrderUnitOfWork.cs) | Gathers pending orders and exposes commit and rollback. |
| [OrderStore.cs](OrderStore.cs) | Checks stock and duplicate identities before publishing a new StoreState. |
| [StockOrder.cs](StockOrder.cs) | Holds the identity and quantity of a staged order. |

## Step-by-Step Execution

Start with [UnitOfWorkExample.cs](UnitOfWorkExample.cs). Stage order 101 for three of the ten available units and read the store before committing. After that commit, stage two more orders. The last exceeds the stock left in the proposed batch, so discard that pending work after commit rejects it.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run "Unit of Work"
```

## Expected Output

```text
Scenario: Recording orders against inventory
Before commit: orders 0, stock 10 units
Commit succeeded: True
After commit: orders 1, stock 7 units
Second commit succeeded: False
After rollback: orders 1, stock 7 units
```

## Unit Tests Explained

The success case checks visibility before and after a commit. Rollback discards pending orders. Insufficient stock and duplicate identities each cause an entire batch to be rejected. [UnitOfWorkTests.cs](../../../../../tests/DesignPatterns.Tests/Application/UnitOfWorkTests.cs)

## When to Use

Use a unit of work when related changes must be accepted together.

## When Not to Use

A single independent store operation can manage its own atomicity. A production database needs enforcement at its transaction boundary.

## Practical Exercise

Change the last order so the batch fits. Predict the number of committed orders and available units, then verify both.

## Related Patterns

[Repository](../Repository/README.md) gives a use case a store-independent access contract.

[Back to Application & Data](../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Learning guide](../../../../../docs/LEARNING_GUIDE.md)
