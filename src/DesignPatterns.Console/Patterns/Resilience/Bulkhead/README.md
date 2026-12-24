# Bulkhead

## Pattern Overview

Slow inventory requests can fill every slot in a shared request pool. Giving inventory and billing separate pools keeps billing available when inventory is full.

**Category** [Resilience](../README.md)

## Difficulty

🟡 **Intermediate**. Follow which requests hold a slot across an await.

## Prerequisites

Know how `Task`, `CancellationToken`, and `try/finally` behave when an asynchronous operation finishes, fails, or is cancelled. Read Timeout first for the cancellation flow, then see how `SemaphoreSlim` limits concurrent work independently for each service. [Timeout](../Timeout/README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order)

## Intent

Contain overload by giving each group of work its own capacity limit.

## The Problem

Checkout makes inventory and billing calls. If both use one shared concurrency limit, several slow inventory requests can prevent even a healthy billing service from receiving work.

## Real-World Analogy

Watertight compartments in a ship contain damage in one compartment so the other compartments retain their function.

## Without the Pattern

Run everything concurrently or put every request behind one shared semaphore. The semaphore limits total concurrency, so whichever dependency consumes all its slots decides which other requests can proceed.

```csharp
using var sharedCapacity = new SemaphoreSlim(1);
await sharedCapacity.WaitAsync(callerToken);
try
{
    await request(callerToken);
}
finally
{
    sharedCapacity.Release();
}
```

## With the Pattern

Create one `ServiceBulkhead` for inventory and one for billing. Each owns a `SemaphoreSlim`. `WaitAsync(0, token)` acquires a slot immediately or returns false when the group's capacity is full. An admitted operation receives the caller's token and holds its slot until its task finishes. The `finally` block releases the slot after success, failure, or cancellation. [SemaphoreSlim.WaitAsync](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim.waitasync?view=net-10.0)

```csharp
using var inventory = new ServiceBulkhead(capacity: 1);
using var billing = new ServiceBulkhead(capacity: 1);
var finishInventory = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var active = inventory.TryRunAsync(token => finishInventory.Task.WaitAsync(token), callerToken);
bool billed;
bool inventoryCompleted;
try
{
    billed = await billing.TryRunAsync(_ => Task.CompletedTask, callerToken);
}
finally
{
    finishInventory.SetResult();
    inventoryCompleted = await active;
}
writeLine($"Billing admitted: {billed}. Inventory completed: {inventoryCompleted}.");
```

While `active` occupies the inventory lane, `billed` can be true. In the runnable example, a second inventory request is also attempted and rejected while the first holds the slot.

[Full runnable example](BulkheadExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    BulkheadExample --> "2" ServiceBulkhead : owns independent lanes
    ServiceBulkhead *-- SemaphoreSlim : owns capacity
    ServiceBulkhead ..> CancellationToken : propagates to the operation
```

## File-by-File Explanation

The `Bulkhead` folder contains the runner and its participating types. Start with [ServiceBulkhead.cs](ServiceBulkhead.cs) and follow admission and release before tracing the two lanes in BulkheadExample.

| File | Role and responsibility |
| --- | --- |
| [BulkheadExample.cs](BulkheadExample.cs) | Holds the inventory slot, runs billing, then releases and reuses the inventory slot. |
| [ServiceBulkhead.cs](ServiceBulkhead.cs) | Owns a lane's semaphore and returns whether an operation was admitted. |

## Step-by-Step Execution

1. Start inventory request 1 and leave its task pending so it holds the only inventory slot.
2. Try inventory request 2. A full lane returns false immediately.
3. Run billing while inventory is still full. Billing acquires its own slot.
4. Complete request 1 and await it. Submit request 2 again and see that it can acquire the released inventory slot.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Bulkhead
```

## Expected Output

```text
Scenario: Isolating inventory and billing requests
Inventory request 1 occupies its slot.
Inventory request 2 admitted: False
Billing completed while inventory was full: True
Inventory request 1 completed: True
Inventory request 2 admitted after release: True
```

## Unit Tests Explained

The tests fill a two-slot lane with controlled tasks and verify that another operation never enters it while billing proceeds. They check that the lane is reusable after success, failure, and cancellation and reject nonpositive capacities. [BulkheadTests.cs](../../../../../tests/DesignPatterns.Tests/Resilience/BulkheadTests.cs)

## Advantages and Disadvantages

| Advantage | Trade-off |
| --- | --- |
| Capacity exhaustion stays within the configured lane. | Unused slots in one lane cannot be borrowed by another in this example. |
| Immediate rejection gives callers a clear admission result. | Callers need a policy for rejection. Retrying immediately can add load to a saturated lane. |

## When to Use

Use separate limits when requests can overload one dependency or tenant independently and another group must keep serving traffic.

## When Not to Use

Use a single limit when callers have the same priority and share one homogeneous resource. Partitioning several mostly idle groups adds capacity to manage.

## Simulation and Production

The example isolates in-flight operation counts within one process. Production isolation may need independent connection or worker pools and measurement of admission rejections. An owner disposes each semaphore after its admitted calls finish. Shared upstream resources can still limit several groups at once. [Azure Architecture Center bulkhead pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/bulkhead)

## Real-World Use Cases

Isolated connection pools for different services, worker quotas for tenants, and separate execution limits for critical and optional workloads.

## Common Beginner Mistakes

Releasing a slot immediately after starting an asynchronous task frees capacity while the work still runs. Hold the slot until the admitted operation completes.

## Practical Exercise

Raise inventory capacity to two and keep the first two requests pending. Verify that a third inventory request is rejected while a billing request still completes.

## Related Patterns

[Circuit Breaker](../CircuitBreaker/README.md) reacts to a history of failures. [Timeout](../Timeout/README.md) bounds one response wait. Compare [Bulkhead and Circuit Breaker](../../../../../docs/PATTERN_COMPARISON.md#bulkhead-vs-circuit-breaker).

## Summary

Give independently limited groups separate capacity and release each admitted slot when its operation finishes.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Resilience](../README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Timeout](../Timeout/README.md) | [Transactional Outbox](../../Integration/TransactionalOutbox/README.md) |
