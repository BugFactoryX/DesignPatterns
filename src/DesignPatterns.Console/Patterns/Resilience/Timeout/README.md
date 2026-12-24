# Timeout

## Pattern Overview

A customer can wait a few seconds for a shipping quote. Once that budget runs out, checkout can continue with an estimate and still account for a quote that arrives later.

**Category** [Resilience](../README.md)

## Difficulty

🟡 **Intermediate**. Follow a task and two sources of cancellation.

## Prerequisites

Know how `Task`, `await`, and `CancellationToken` work together. Follow the deadline using `TimeProvider` and distinguish cancelling the wait from how the service responds to the cancellation signal. [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order)

## Intent

Bound how long the caller waits for an operation. Pass the same time budget to work that supports cooperative cancellation.

## The Problem

If the carrier takes a minute to respond, a checkout that awaits it directly can keep the customer on a loading screen for that minute. A customer who leaves checkout should also be able to cancel the request.

## Real-World Analogy

A customer agrees to wait five minutes for a table. At the agreed cutoff the customer can choose another plan even if a table becomes available later.

## Without the Pattern

Await the quote task and show its price. This is straightforward for predictable work. A slow or stalled carrier can keep the wait open indefinitely unless the caller or transport already enforces a deadline.

```csharp
var quote = await responseTask;
```

## With the Pattern

An absolute deadline fixes the cutoff when the request starts. A relative timeout passed to a wait measures a fresh duration from the start of that wait. `RequestDeadline` starts one native timer at construction using a `TimeProvider`, so every wait shares the same cutoff.

`WaitAsync` rejects a wait that begins at or after the deadline with `TimeoutException`. The same rule applies if the task finished before the deadline and the caller started waiting later. A regular `Task` exposes its completion status. Code that needs to know when it completed must record the completion time separately.

`RequestDeadline` links the deadline and caller cancellation and exposes the linked `RequestToken` to the operation. If both signals are present when the wait begins or when cancellation of the linked request is handled, caller cancellation takes priority. It throws `OperationCanceledException` with the caller's token. For a wait already in progress, `Task.WaitAsync` observes the task's result, its original failure, or cancellation of the wait. [Task.WaitAsync](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1.waitasync?view=net-10.0)

```csharp
var clock = new ManualDeadlineClock();
var limit = TimeSpan.FromSeconds(5);
using var deadline = new RequestDeadline(limit, clock, callerToken);
var response = new TaskCompletionSource<decimal>(TaskCreationOptions.RunContinuationsAsynchronously);
var wait = deadline.WaitAsync(response.Task);
clock.Advance(limit);
try
{
    writeLine($"Quote: {await wait} EUR.");
}
catch (TimeoutException)
{
    writeLine("Deadline elapsed.");
}
finally
{
    response.SetResult(31m);
    writeLine($"Service result: {await response.Task} EUR.");
}
```

The snippet models a quote service that ignores cancellation. A cooperative service takes `deadline.RequestToken` when the request starts. The runner completes and observes the original task after observing the timeout.

The controlled clock tracks the timer currently scheduled by the simulation. Firing, unscheduling, or disposing it releases the clock's active slot. An inactive timer can be rearmed when that slot is free. Rearming while another deadline is active is rejected.

[Full runnable example](TimeoutExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    TimeoutExample ..> ManualDeadlineClock : advances
    TimeoutExample ..> RequestDeadline : owns for a request
    RequestDeadline --> CancellationTokenSource : owns and disposes
    RequestDeadline ..> TimeProvider : uses
    TimeProvider <|-- ManualDeadlineClock
    ManualDeadlineClock *-- DeadlineTimer : schedules
    ITimer <|.. DeadlineTimer
```

## File-by-File Explanation

The `Timeout` folder contains the runner and its participating types. Start with [RequestDeadline.cs](RequestDeadline.cs) and follow the linked token through ManualDeadlineClock and TimeoutExample.

| File | Role and responsibility |
| --- | --- |
| [TimeoutExample.cs](TimeoutExample.cs) | Runs on-time, late, and caller-cancelled quote requests. It observes the late service result. |
| [RequestDeadline.cs](RequestDeadline.cs) | Owns the deadline and linked cancellation sources and classifies cancellation of the wait. |
| [ManualDeadlineClock.cs](ManualDeadlineClock.cs) | Tracks one active deadline and advances only when asked. An inactive timer can be armed when the slot is free. |

## Step-by-Step Execution

1. Return a 24 EUR quote before the five-second deadline.
2. Start a second quote that ignores the request token. Advance the clock by five seconds and observe the timeout.
3. Finish the second quote and await the original task. The result is late even though the operation eventually completed.
4. Start a cooperative quote, cancel it from the caller, and observe cancellation before the clock advances.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Timeout
```

## Expected Output

```text
Scenario: Waiting for a shipping quote
On-time quote: 24.00 EUR.
Deadline elapsed. The caller stopped waiting.
Uncooperative service still pending: True
Late service result observed: 31.00 EUR.
Caller cancellation was reported separately from timeout.
Cooperative service cancelled: True
```

## Unit Tests Explained

The tests place the response just before expiry, expire a pending wait without finishing the original task, cancel from the caller, and verify that independent service faults and cancellation keep their identity. They also check timer disposal, rearming, rejection of overlapping active deadlines, and nonpositive limits. A negative delay other than the infinite sentinel leaves the existing schedule intact. [TimeoutTests.cs](../../../../../tests/DesignPatterns.Tests/Resilience/TimeoutTests.cs)

## Advantages and Disadvantages

| Advantage | Trade-off |
| --- | --- |
| The caller can move on after a defined response budget. | The service may finish or apply a side effect later. The original task still needs an owner to observe its result or failure. |
| Deadline and caller cancellation can lead to different responses. | Several independent timers can produce confusing outcomes. A caller that retries needs one coordinated budget. |

## When to Use

Use a deadline when the caller can recover, show a fallback, or report a clear failure after a remote or long-running request takes too long.

## When Not to Use

Use the existing coordinated deadline when the caller or transport already enforces the end-to-end budget. Adding timers around short local work can complicate the code without improving responsiveness.

## Simulation and Production

This simulation moves a one-shot clock from one call site and creates the quote tasks in memory. A real request can use `TimeProvider.System` and pass the linked token to network I/O. If the operation ignores cancellation, the deadline only ends the wait, so its owner still needs a way to observe completion or failure. A cancelled wait can leave the outcome of a remote write uncertain.

## Real-World Use Cases

Shipping quotations, remote search requests, and cancellable background work with an end-to-end response budget.

## Common Beginner Mistakes

Assuming an expired wait stopped its original task can lose a late failure or leave an external write unresolved. Keep an owner for the original task and propagate cooperative cancellation.

## Practical Exercise

Advance the manual clock to the deadline, complete the quote, and then call `WaitAsync`. Repeat with a quote completed one tick before the deadline and start the wait one tick after it. Compare both outcomes with starting the wait while the completed quote is still within the deadline.

## Related Patterns

[Retry](../Retry/README.md) decides whether another attempt is appropriate. [Bulkhead](../Bulkhead/README.md) limits how many requests use one group's capacity. Compare [Retry and Timeout](../../../../../docs/PATTERN_COMPARISON.md#retry-vs-timeout).

## Summary

Use one deadline for the request, preserve caller cancellation and account for work that finishes after the wait ends.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Resilience](../README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Publisher-Subscriber](../../Integration/PublisherSubscriber/README.md) | [Bulkhead](../Bulkhead/README.md) |
