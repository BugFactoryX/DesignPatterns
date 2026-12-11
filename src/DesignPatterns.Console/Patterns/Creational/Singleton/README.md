# Singleton

## Overview

Two callers read a shared configuration instance for display and paging.

## Category

[Creational](../README.md)

## Difficulty

**Intermediate**. Distinguish safe initialization from safe access to shared state.

## Intent

Provides one lazily initialized, thread-safe application configuration.

## Problem

Multiple callers need the same application-wide values. Independent construction leaves each caller responsible for choosing them consistently.

## Without the Pattern

Explicitly pass the same immutable settings object. This works well when composition can reach both callers.

```csharp
var settings = new { Theme = "Dark", PageSize = 20 };
ShowDashboard(settings.Theme);
ShowResults(settings.PageSize);
```

## Solution

Make construction private and expose the one instance through `Lazy<T>`. `ExecutionAndPublication` coordinates initialization across threads. Configuration properties are read-only.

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
- [`SingletonExample`](SingletonExample.cs) creates and runs the scenario.

## Folder Structure

```text
Singleton/
├── ApplicationConfiguration.cs
├── SingletonExample.cs
└── README.md
```

## Implementation

The first access initializes the instance. Later accesses return the same reference.

```csharp
var display = ApplicationConfiguration.Instance;
var paging = ApplicationConfiguration.Instance;
var shared = ReferenceEquals(display, paging);
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Singleton
```

## Expected Output

```text
Scenario: Shared application configuration
Theme: Dark
Page size: 20
Same instance: True
```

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

## Common Mistakes

Thread-safe creation leaves later mutations to the object's own synchronization policy. Adding live mutable properties here would introduce shared state and new race conditions.

## Related Patterns

- [Abstract Factory](../../Creational/AbstractFactory/README.md) can receive a long-lived factory through normal dependency passing.

## Summary

Treat singleton identity and thread safety of the instance's data as separate concerns.
