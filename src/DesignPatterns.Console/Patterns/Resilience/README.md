# Resilience patterns

These examples let you trace failure handling and resource limits using controlled operations and time. Start with Retry to follow a bounded series of attempts, then use Circuit Breaker to see when calling the dependency should pause.

| Lesson | Follow the runner |
| --- | --- |
| [Retry](Retry/README.md) | [Record planned waits and recover a stock read](Retry/RetryExample.cs). |
| [Circuit Breaker](CircuitBreaker/README.md) | [Open the circuit and probe for recovery](CircuitBreaker/CircuitBreakerExample.cs). |
| [Timeout](Timeout/README.md) | [Compare a late quote with a cancelled request](Timeout/TimeoutExample.cs). |
| [Bulkhead](Bulkhead/README.md) | [Fill the inventory lane and complete billing independently](Bulkhead/BulkheadExample.cs). |

[Back to categories](../README.md) · [Resilience tests](../../../../tests/DesignPatterns.Tests/Resilience/README.md)
