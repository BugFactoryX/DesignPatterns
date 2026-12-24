# Resilience tests

These fixtures control the operation and clock so timing does not depend on the machine. Read the assertion on the next attempt or state after each arrange and act.

- [RetryTests.cs](RetryTests.cs) verifies bounded retry and the exact schedule for transient failures. Permanent errors and cancellation propagate on the first attempt.
- [CircuitBreakerTests.cs](CircuitBreakerTests.cs) verifies the failure threshold, cooldown, and recovery outcomes. Competing calls stay blocked during the clock read and the probe.
- [TimeoutTests.cs](TimeoutTests.cs) advances a manual clock and checks on-time responses, expired waits, late task completion, cancellation sources, timer disposal, and rearming of the clock's active deadline.
- [BulkheadTests.cs](BulkheadTests.cs) fills inventory slots with pending tasks, proves billing can still execute, and verifies slot reuse after success, failure, and cancellation.

[Test project](../README.md) · [Resilience lessons](../../../src/DesignPatterns.Console/Patterns/Resilience/README.md)
