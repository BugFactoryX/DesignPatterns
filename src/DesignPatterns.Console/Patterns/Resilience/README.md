# Resilience patterns

These examples let you trace failure handling without a running service or wall-clock delay. Start with Retry to follow a bounded series of attempts, then use Circuit Breaker to see when calling the dependency should pause.

| Lesson | Follow the runner |
| --- | --- |
| [Retry](Retry/README.md) | [Record planned waits and recover a stock read](Retry/RetryExample.cs). |
| [Circuit Breaker](CircuitBreaker/README.md) | [Open the circuit and probe for recovery](CircuitBreaker/CircuitBreakerExample.cs). |

Timeout and Bulkhead are planned in the [roadmap](../../../../docs/ROADMAP.md#planned-examples).

[Back to categories](../README.md) · [Resilience tests](../../../../tests/DesignPatterns.Tests/Resilience/README.md)
