# Circuit Breaker

## Pattern Overview

A shipping quote provider starts failing. The circuit pauses calls, then admits one probe when its cooldown has elapsed.

**Category** [Resilience](../README.md)

## Difficulty

🟡 **Intermediate**. Trace failures and recovery through three states.

## Prerequisites

Know how an enum represents state and how a delegate and `DateTimeOffset` let the example advance its clock. Read Retry first, then follow how consecutive failures open the circuit, how the cooldown works, and when a recovery probe can run. [Retry](../Retry/README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order)

## Intent

Protect a failing dependency while leaving a controlled route to recovery.

## The Problem

If every request keeps calling a failing provider, the caller and provider can spend all their time processing predictable failures.

## Real-World Analogy

A circuit breaker interrupts a circuit during a fault. A reset lets the system check whether normal operation can resume.

## Without the Pattern

Call the provider on every quote request and return its result. Once repeated failures become likely, continued calls add work to an already failing path.

## With the Pattern

CircuitBreaker counts consecutive expected failures while Closed. It becomes Open at the threshold and blocks calls during the cooldown. The next call enters HalfOpen and runs a single probe. Success closes the circuit. A failed or throwing probe opens it again. The demonstration uses a clock advanced by the runner and synchronous state scoped to one breaker. A nested call on the same breaker returns `Blocked` immediately. Only the outer attempt contributes to the state and failure count. Different breakers can execute independently.

A failed clock read leaves the circuit Open. When the opening time is unknown, the next successful read starts a full cooldown. If the probe and the clock both throw while reopening, the probe's original exception and stack trace reach the caller. A standalone clock failure propagates from the call that reads the clock.

```csharp
var now = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
var breaker = new CircuitBreaker(2, TimeSpan.FromSeconds(30), () => now);
var result = breaker.Execute(() => false);
```

## UML Class Diagram

```mermaid
classDiagram
    CircuitBreaker --> CircuitState : owns
    CircuitBreaker ..> CircuitOutcome : returns
    CircuitBreakerExample ..> CircuitBreaker : calls
```

## File-by-File Explanation

| File | Responsibility |
| --- | --- |
| [CircuitBreakerExample.cs](CircuitBreakerExample.cs) | Runs failed quotes, a blocked call, and a successful probe with a controlled clock. |
| [CircuitBreaker.cs](CircuitBreaker.cs) | Owns the failure threshold, cooldown, and state transitions. |
| [CircuitState.cs](CircuitState.cs) | Names Closed, Open, and HalfOpen. |
| [CircuitOutcome.cs](CircuitOutcome.cs) | Reports successful, failed, and blocked attempts to callers. |

## Step-by-Step Execution

Start with [CircuitBreakerExample.cs](CircuitBreakerExample.cs). Fail two quotes and observe the circuit opening. Try a call during cooldown. Advance the clock by 30 seconds, then watch the next attempt enter HalfOpen before the successful probe closes it.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run "Circuit Breaker"
```

## Expected Output

```text
Scenario: Protecting shipping quote requests
First quote: Failed, circuit Closed
Second quote: Failed, circuit Open
During cooldown: Blocked, circuit Open
Recovery probe: circuit HalfOpen
Probe result: Succeeded, circuit Closed
```

## Unit Tests Explained

The tests cover opening at the threshold, blocking without executing the operation, one probe, reset after success, and reopening after a failed or throwing probe. They also cover blocked nested execution, recovery after a closed-state exception, and independent breaker instances. The clock failure tests cover repeated clock errors, preservation of the original probe exception, and a full cooldown before a successful or failed recovery probe. [CircuitBreakerTests.cs](../../../../../tests/DesignPatterns.Tests/Resilience/CircuitBreakerTests.cs)

## When to Use

Add a circuit breaker around a dependency whose repeated failures can hurt callers or the dependency itself.

## When Not to Use

Use simpler error handling for a local computation that fails validation. Choose a production implementation with concurrency-safe state, failure classification, and diagnostics for shared traffic.

## Practical Exercise

Return false from the recovery probe. Use the controlled clock to show that the full cooldown begins again.

## Related Patterns

[Retry](../Retry/README.md) repeats selected attempts. [State](../../Behavioral/State/README.md) is another way to model state-dependent behavior.

[Back to Resilience](../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Learning guide](../../../../../docs/LEARNING_GUIDE.md)
