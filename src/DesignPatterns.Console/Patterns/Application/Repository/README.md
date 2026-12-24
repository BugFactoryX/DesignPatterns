# Repository

## Pattern Overview

An order dispatcher loads an order by number, marks it as ready, and saves the result. The example uses an in-memory repository.

**Category** [Application & Data](../README.md)

## Difficulty

🟡 **Intermediate**. Follow a use case through an interface into a store.

## Prerequisites

Know how to pass an interface implementation into a constructor and look up a value in a typed collection. Follow how the dispatch service finds and saves orders by number through the same contract. [Dependency injection](../../../../../docs/LEARNING_GUIDE.md#dependency-injection)

## Intent

Give business code a feature-specific way to retrieve and save orders.

## The Problem

Dispatch needs to look up an order and save its new status. A storage change should stay inside the component responsible for finding and storing orders.

## Real-World Analogy

A desk clerk asks for a particular file by number. The archive decides where that file is kept.

## Without the Pattern

The dispatcher could own a list and edit it itself. Once several use cases need to look up and replace orders, the storage decisions would spread across the application.

```csharp
var orderIndex = orders.FindIndex(order => order.Number == orderNumber);
if (orderIndex >= 0)
{
    orders[orderIndex] = orders[orderIndex] with { ReadyToShip = true };
}
```

## With the Pattern

OrderDispatch depends on IOrderRepository. InMemoryOrderRepository looks up orders by number and replaces the record for an existing identity. The dispatcher owns the decision to mark the order ready. The store is local to this example.

```csharp
var repository = new InMemoryOrderRepository();
repository.Save(new DispatchOrder(101, "Budapest"));
var ready = new OrderDispatch(repository).MarkReady(101);
```

[Full runnable example](RepositoryExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class IOrderRepository
    <<interface>> IOrderRepository
    IOrderRepository <|.. InMemoryOrderRepository
    InMemoryOrderRepository o-- DispatchOrder : stores
    OrderDispatch --> IOrderRepository : uses
    RepositoryExample ..> OrderDispatch : calls
```

## File-by-File Explanation

The `Repository` folder contains the runner and its participating types. Start with [IOrderRepository.cs](IOrderRepository.cs) and read OrderDispatch and then the in-memory implementation.

| File | Role and responsibility |
| --- | --- |
| [RepositoryExample.cs](RepositoryExample.cs) | Seeds the repository and shows a stored order and a missing order. |
| [OrderDispatch.cs](OrderDispatch.cs) | Finds an order and decides whether it can be marked ready. |
| [IOrderRepository.cs](IOrderRepository.cs) | Defines the order lookup and save operations that the use case needs. |
| [InMemoryOrderRepository.cs](InMemoryOrderRepository.cs) | Finds and replaces records by order number in a typed list. |
| [DispatchOrder.cs](DispatchOrder.cs) | Carries the order identity, destination, and readiness. |

## Step-by-Step Execution

1. Save order 101 in the repository.
2. Ask the dispatcher to mark it ready and read it again from the repository.
3. Ask for order 404 and observe that it is absent.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Repository
```

## Expected Output

```text
Scenario: Preparing an order for dispatch
Order 101 is ready for Budapest.
Stored as ready: True
Order 404 was not found.
```

## Unit Tests Explained

The tests check that dispatch persists readiness by identity, that a missing order leaves the other records alone, and that saving the same identity replaces its details. [RepositoryTests.cs](../../../../../tests/DesignPatterns.Tests/Application/RepositoryTests.cs)

## Advantages and Disadvantages

Dispatch depends on the order contract while storage can change independently. A repository adds a boundary that must express the persistence semantics business callers need.

## When to Use

Add a repository when business operations should depend on order retrieval and persistence with a clear contract.

## When Not to Use

Keep a collection local when one short routine owns its data and no independent use case consumes it.

## Real-World Use Cases

Order dispatch, account lookup, and customer profile updates through a domain-specific storage contract.

## Common Beginner Mistakes

A generic CRUD interface can expose operations the business use case cannot safely perform. Define retrieval and update behavior that matches the feature.

## Practical Exercise

Implement a second in-memory repository backed by keyed lookup. Use it with OrderDispatch and check the same three contracts.

## Related Patterns

[Unit of Work](../UnitOfWork/README.md) adds a commit boundary around changes that belong together.

## Summary

Keep the decision to mark an order ready in the dispatch operation and keep identity-based persistence in the repository.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Application & Data](../README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Result](../Result/README.md) | [Unit of Work](../UnitOfWork/README.md) |
