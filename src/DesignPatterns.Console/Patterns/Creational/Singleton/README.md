# Singleton

## Pattern Overview

Two callers read a shared configuration instance for display and paging.

**Category** [Creational](../README.md)

## Difficulty

🟡 **Intermediate**. Distinguish safe initialization from safe access to shared state.

## Prerequisites

Know what an instance is and how `ReferenceEquals()` differs from comparing the values in two objects. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#classes-and-objects).

## Intent

Provides one lazily initialized, thread-safe application configuration.

## The Problem

Multiple callers need the same application-wide values. Independent construction leaves each caller responsible for choosing them consistently.

## Real-World Analogy

Two staff members consult the same read-only copy of an office schedule at the front desk. They agree on the schedule because both use the same physical copy.

## Without the Pattern

Explicitly pass the same immutable settings object.

```csharp
var settings = new { Theme = "Dark", PageSize = 20 };
Console.WriteLine($"Dashboard theme: {settings.Theme}");
Console.WriteLine($"Rows per page: {settings.PageSize}");
```

## Why the Previous Solution Becomes a Problem

Passing one immutable value from the composition point is often the easiest design. A dedicated instance can help when there is an explicit requirement for one shared object and several callers reach it independently. Global access also makes ownership less visible.

## With the Pattern

`ApplicationConfiguration` has a private constructor and uses a single `Lazy<ApplicationConfiguration>` field. `Instance` initializes that object on demand and returns the same reference on later calls.

```csharp
var display = ApplicationConfiguration.Instance;
var paging = ApplicationConfiguration.Instance;
var shared = ReferenceEquals(display, paging);
```

[Full runnable example](SingletonExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class ApplicationConfiguration {
        +ApplicationConfiguration Instance$
        +string Theme
        +int PageSize
    }
    ApplicationConfiguration ..> ApplicationConfiguration : supplies shared instance
```

## Pattern Participants

- [`ApplicationConfiguration`](ApplicationConfiguration.cs) owns instance creation and exposes immutable configuration data.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Singleton/
├── ApplicationConfiguration.cs
├── SingletonExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`ApplicationConfiguration.cs`](ApplicationConfiguration.cs) | Singleton | Uses a private constructor and lazy, thread-safe initialization for one instance. | Provides one stable set of read-only configuration values for all callers in this type context. |
| [`SingletonExample.cs`](SingletonExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`ApplicationConfiguration.cs`](ApplicationConfiguration.cs). Read [`SingletonExample.cs`](SingletonExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Singleton
```

1. The runner reads `ApplicationConfiguration.Instance` for display settings. The first value access creates the shared configuration if needed.
2. A second read, for paging settings, obtains the same object. Its read-only `Theme` and `PageSize` properties can be used by both callers.
3. The runner calls `ReferenceEquals()` and prints `True`, demonstrating identity as well as consistent values.

## Expected Output

```text
Scenario: Shared application configuration
Theme: Dark
Page size: 20
Same instance: True
```

## Unit Tests Explained

[Open SingletonTests.cs](../../../../../tests/DesignPatterns.Tests/Creational/SingletonTests.cs) to see what the example guarantees.

- `CallersShareTheSameImmutableConfiguration` checks reference identity and the exposed values.
- `ParallelAccessReturnsOneInstance` checks that concurrent readers get the same instance.

## When to Use

Use a singleton when a type must enforce a single shared instance within its runtime type context.

## When Not to Use

Construct a scoped configuration once and pass it explicitly when tenants, tests, or requests need different values.

## Advantages

A private constructor and synchronized lazy initialization enforce identity with little code.

## Disadvantages

Global access hides dependencies and can make isolation and replacement difficult.

## Real-World Use Cases

A process-wide immutable configuration or a single shared coordinator with an explicit lifecycle.

## Common Beginner Mistakes

Thread-safe creation leaves later mutations to the object's own synchronization policy. Adding live mutable properties here would introduce shared state and new race conditions.

## Practical Exercise

Compare two reads of `Instance`. Then sketch how you would pass display settings explicitly into another class if a test needed a different theme for each call.

## Related Patterns

- [Abstract Factory](../../Creational/AbstractFactory/README.md) can receive a long-lived factory through normal dependency passing.

## Summary

Treat singleton identity and thread safety of the instance's data as separate concerns.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Creational](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Abstract Factory](../AbstractFactory/README.md) | [Composite](../../Structural/Composite/README.md) |
