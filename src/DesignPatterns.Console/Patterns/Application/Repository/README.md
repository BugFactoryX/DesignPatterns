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

## With the Pattern

OrderDispatch depends on IOrderRepository. InMemoryOrderRepository looks up orders by number and replaces the record for an existing identity. The dispatcher owns the decision to mark the order ready. The store is local to this example.

```csharp
var repository = new InMemoryOrderRepository();
repository.Save(new DispatchOrder(101, "Budapest"));
var ready = new OrderDispatch(repository).MarkReady(101);
```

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

| File | Responsibility |
| --- | --- |
| [RepositoryExample.cs](RepositoryExample.cs) | Seeds the repository and shows a stored order and a missing order. |
| [OrderDispatch.cs](OrderDispatch.cs) | Finds an order and decides whether it can be marked ready. |
| [IOrderRepository.cs](IOrderRepository.cs) | Defines the order lookup and save operations that the use case needs. |
| [InMemoryOrderRepository.cs](InMemoryOrderRepository.cs) | Finds and replaces records by order number in a typed list. |
| [DispatchOrder.cs](DispatchOrder.cs) | Carries the order identity, destination, and readiness. |

## Step-by-Step Execution

Start with [RepositoryExample.cs](RepositoryExample.cs). Save order 101, ask the dispatcher to mark it ready, and read it again from the repository. Then ask for an order that is absent.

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

## When to Use

Add a repository when business operations should depend on order retrieval and persistence with a clear contract.

## When Not to Use

Keep a collection local when one short routine owns its data and no independent use case consumes it.

## Practical Exercise

Implement a second in-memory repository backed by keyed lookup. Use it with OrderDispatch and check the same three contracts.

## Related Patterns

[Unit of Work](../UnitOfWork/README.md) adds a commit boundary around changes that belong together.

[Back to Application & Data](../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Learning guide](../../../../../docs/LEARNING_GUIDE.md)
