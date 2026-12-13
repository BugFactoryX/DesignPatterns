# Retry

## Pattern Overview

A stock lookup fails twice and then succeeds. The retry policy repeats only transient failures and records the planned waits.

**Category** [Resilience](../README.md)

## Difficulty

🟡 **Intermediate**. Follow an exception filter and a bounded retry schedule.

## Prerequisites

Know how a `Func<T>` delegate wraps an operation, how a `catch` filter selects exceptions, and how `TimeSpan` represents a delay. A transient failure can clear on a later attempt. Follow the attempt limit and identify the failures that end the operation immediately. [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order)

## Intent

Recover from short-lived failures with a finite number of attempts.

## The Problem

A temporary outage can cause a read to fail even though a later attempt would work. Retrying permanent failures or repeating unsafe side effects can make the original problem worse.

## Real-World Analogy

If a shop's inventory display is temporarily unavailable, try again a little later. A request for an invalid product code still needs correction.

## Without the Pattern

Call the lookup once and report any failure. A simple loop can help with transient faults, but making it unbounded or catching every exception breaks predictable error handling.

## With the Pattern

RetryPolicy runs a caller-supplied operation and catches TransientStockException only while attempts remain. Before an additional try it passes a planned delay to the caller. The example records increasing waits and executes immediately, so no wall-clock delay affects it. A permanent exception or cancellation propagates immediately.

```csharp
var delays = new List<TimeSpan>();
var failuresLeft = 1;
var retry = new RetryPolicy(maxAttempts: 2);
var units = retry.Execute(() =>
{
    if (failuresLeft-- > 0)
    {
        throw new TransientStockException("Temporarily unavailable.");
    }

    return 7;
}, delays.Add);
```

## UML Class Diagram

```mermaid
classDiagram
    RetryPolicy ..> TransientStockException : filters
    RetryExample ..> RetryPolicy : executes
    RetryExample ..> TransientStockException : simulates
```

## File-by-File Explanation

| File | Responsibility |
| --- | --- |
| [RetryExample.cs](RetryExample.cs) | Scripts two transient failures and a successful stock read, and records the retry schedule. |
| [RetryPolicy.cs](RetryPolicy.cs) | Enforces the maximum attempt count, selects eligible failures, and calculates the next planned wait. |
| [TransientStockException.cs](TransientStockException.cs) | Identifies the only expected retryable fault in this demonstration. |

## Step-by-Step Execution

Start with [RetryExample.cs](RetryExample.cs). Observe the first failure and the one-second planned wait. The second failure records a two-second wait. The third attempt succeeds and returns the stock count.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Retry
```

## Expected Output

```text
Scenario: Recovering a stock lookup
Attempt 1: stock service temporarily unavailable.
Planned wait: 1 s (simulated)
Attempt 2: stock service temporarily unavailable.
Planned wait: 2 s (simulated)
Attempt 3: lookup succeeded.
Units in stock: 7
```

## Unit Tests Explained

Tests verify the delay sequence, successful recovery, and propagation of the last error on exhaustion. A permanent failure and cancellation each make exactly one attempt. [RetryTests.cs](../../../../../tests/DesignPatterns.Tests/Resilience/RetryTests.cs)

## When to Use

Retry transient faults when another attempt is safe. A stock read is a simple idempotent operation.

## When Not to Use

Surface permanent errors immediately. Establish idempotency before repeating writes or payments that could take effect more than once.

## Practical Exercise

Make every attempt fail transiently. Verify the last exception remains visible and the policy schedules one fewer wait than the number of attempts.

## Related Patterns

[Circuit Breaker](../CircuitBreaker/README.md) stops issuing calls for a while after repeated failures.

[Back to Resilience](../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Learning guide](../../../../../docs/LEARNING_GUIDE.md)
