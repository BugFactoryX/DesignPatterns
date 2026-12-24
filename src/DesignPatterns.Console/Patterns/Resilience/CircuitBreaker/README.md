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

```csharp
var quoteAvailable = requestQuote();
```

## With the Pattern

CircuitBreaker counts consecutive expected failures while Closed. It becomes Open at the threshold and blocks calls during the cooldown. The next call enters HalfOpen and runs a single probe. Success closes the circuit. A failed or throwing probe opens it again. The runner advances a simulated clock. Each breaker admits one synchronous attempt at a time. An atomic check reserves the attempt before reading the clock. Concurrent or nested calls on that breaker return `Blocked` immediately. Only the admitted attempt can change the state or failure count. Different breakers can execute independently.

A failed clock read leaves the circuit Open. When the opening time is unknown, the next successful read starts a full cooldown. If the probe and the clock both throw while reopening, the probe's original exception and stack trace reach the caller. A standalone clock failure propagates from the call that reads the clock.

```csharp
var now = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
var breaker = new CircuitBreaker(2, TimeSpan.FromSeconds(30), () => now);
var result = breaker.Execute(() => false);
```

[Full runnable example](CircuitBreakerExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    CircuitBreaker --> CircuitState : owns
    CircuitBreaker ..> CircuitOutcome : returns
    CircuitBreakerExample ..> CircuitBreaker : calls
```

## File-by-File Explanation

The `CircuitBreaker` folder contains the runner and its participating types. Start with [CircuitBreaker.cs](CircuitBreaker.cs) and follow the state transitions and then the simulated clock in CircuitBreakerExample.

| File | Role and responsibility |
| --- | --- |
| [CircuitBreakerExample.cs](CircuitBreakerExample.cs) | Runs failed quotes, a blocked call, and a successful probe with a controlled clock. |
| [CircuitBreaker.cs](CircuitBreaker.cs) | Owns the failure threshold, cooldown, and state transitions. |
| [CircuitState.cs](CircuitState.cs) | Names Closed, Open, and HalfOpen. |
| [CircuitOutcome.cs](CircuitOutcome.cs) | Reports successful, failed, and blocked attempts to callers. |

## Step-by-Step Execution

1. Fail two shipping quotes to open the circuit.
2. Try a call during cooldown and observe that it is blocked.
3. Advance the clock by 30 seconds. The next call enters HalfOpen and the successful probe closes the circuit.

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

The tests cover opening at the threshold, blocking without executing the operation, one probe, reset after success, and reopening after a failed or throwing probe. They also check that competing calls stay blocked during the recovery clock read and the probe, that nested calls stay blocked, that a closed-state exception releases the attempt, and that separate breakers operate independently. The clock failure tests cover repeated clock errors, preservation of the original probe exception, and a full cooldown before a successful or failed recovery probe. [CircuitBreakerTests.cs](../../../../../tests/DesignPatterns.Tests/Resilience/CircuitBreakerTests.cs)

## Advantages and Disadvantages

Blocking calls during a failure period reduces work against a failing dependency. A breaker needs meaningful failure criteria and a recovery policy that avoids reopening too early.

## When to Use

Add a circuit breaker around a dependency whose repeated failures can hurt callers or the dependency itself.

## When Not to Use

Use simpler error handling for a local computation that fails validation. Choose a production implementation with concurrency-safe state, failure classification, and diagnostics for shared traffic.

## Real-World Use Cases

Remote quotation services, a repeatedly unavailable search backend, and calls to a dependency experiencing sustained faults.

## Common Beginner Mistakes

Allowing every caller to probe as soon as the cooldown expires can overwhelm a recovering dependency. This example also limits closed-state execution to one call per breaker. A production policy may allow several simultaneous calls while closed.

## Practical Exercise

Return false from the recovery probe. Use the controlled clock to show that the full cooldown begins again.

## Related Patterns

[Retry](../Retry/README.md) repeats selected attempts. [State](../../Behavioral/State/README.md) is another way to model state-dependent behavior.

## Summary

Count eligible failures, pause calls for the cooldown and use a controlled probe to decide whether to resume.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Resilience](../README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Retry](../Retry/README.md) | [Publisher-Subscriber](../../Integration/PublisherSubscriber/README.md) |
