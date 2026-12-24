# Chain of Responsibility

## Pattern Overview

Expenses move from a team lead to a manager and then to a director until an approval limit covers the amount.

**Category** [Behavioral](../README.md)

## Difficulty

🟡 **Intermediate**. Trace how a request advances and how the chain can decline it.

## Prerequisites

Know how an object can hold a reference to another object or have no successor. This example delegates the approval request recursively. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#classes-and-objects).

## Intent

Passes an approval request along linked handlers until one can decide.

## The Problem

If clients decide the destination, each client needs to know the current approval rules and order.

## Real-World Analogy

An expense form starts with a team lead. They sign within their allowance, and pass larger requests to the next manager. The final reviewer can still decline a request outside the entire chain.

## Without the Pattern

A single conditional is compact for a fixed approval ladder.

```csharp
string? approver = amount switch
{
    <= 100m => "Team Lead",
    <= 1000m => "Manager",
    <= 5000m => "Director",
    _ => null
};
```

## Why the Previous Solution Becomes a Problem

A single switch is clear when the approval ladder is permanent. Reordering steps or using a different ladder for another team turns that switch into a central place that knows about every possible route.

## With the Pattern

An `ApprovalHandler` represents one nonempty role name, one nonnegative approval limit, and an optional successor. Each handler applies the same local rule, so the caller can decide the path when it assembles the chain. A handler with a zero limit forwards every valid positive request to its successor.

```csharp
var manager = new ApprovalHandler("Manager", 1000m);
var teamLead = new ApprovalHandler("Team Lead", 100m, manager);
var approver = teamLead.Approve(450m);
```

[Full runnable example](ChainOfResponsibilityExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class ApprovalHandler {
        +Approve(decimal amount) string?
    }
    ApprovalHandler --> "0..1" ApprovalHandler : next
```

## Pattern Participants

- [`ApprovalHandler`](ApprovalHandler.cs) represents one responsibility level. Its successor represents the next level.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
ChainOfResponsibility/
├── ApprovalHandler.cs
├── ChainOfResponsibilityExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`ApprovalHandler.cs`](ApprovalHandler.cs) | Handler | Checks its approval limit and delegates to its optional successor. | Allows different chains to be composed from the same handler type. |
| [`ChainOfResponsibilityExample.cs`](ChainOfResponsibilityExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`ApprovalHandler.cs`](ApprovalHandler.cs). Read [`ChainOfResponsibilityExample.cs`](ChainOfResponsibilityExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run "Chain of Responsibility"
```

1. The runner links director, manager, and team lead in ascending order of authority by passing each successor into a constructor.
2. Every amount starts at `teamLead.Approve()`. A handler approves within its own limit or forwards to the next node.
3. The 80, 450, and 2,500 euro requests stop at different handlers. The 8,000 euro request reaches the end of the chain and returns `null`, which the runner prints as a decline.

A €450 request reaches the manager after the team lead forwards it.

```mermaid
sequenceDiagram
    participant Example as ChainOfResponsibilityExample
    participant Lead as ApprovalHandler (Team Lead)
    participant Manager as ApprovalHandler (Manager)
    Example->>Lead: Approve(450m)
    Lead->>Manager: Approve(450m)
    Manager-->>Lead: Manager
    Lead-->>Example: Manager
```

## Expected Output

```text
Scenario: Expense approvals
80 EUR: Approved by Team Lead
450 EUR: Approved by Manager
2500 EUR: Approved by Director
8000 EUR: No handler can approve
```

## Unit Tests Explained

[Open ChainOfResponsibilityTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/ChainOfResponsibilityTests.cs) to see what the example guarantees.

- `FirstEligibleHandlerApprovesOrTheChainDeclines` checks all three approval levels and the result when nobody can approve.
- `InvalidAmountIsRejected` checks that an amount outside the valid input range is rejected before routing.
- The handler construction tests reject empty names and negative limits and verify that a zero-limit handler passes a request along the chain.

## When to Use

Use a chain if several handlers may process a request and their order is meaningful or configurable.

## When Not to Use

Keep one expression for a small fixed decision that callers already reach through one function.

## Advantages

Changing the order or adding a level changes composition while callers keep sending requests to one handler.

## Disadvantages

You must define what happens when no handler handles the request. Long chains also add traversal cost.

## Real-World Use Cases

Escalation tiers, logging filters, and validation pipelines.

## Common Beginner Mistakes

Placing a high-limit handler first bypasses narrower handlers, because the first eligible handler wins.

## Practical Exercise

Insert an imagined finance lead with a €2,000 limit between manager and director. Work out who approves €1,500 and €2,500, and why the caller can still start at the team lead.

## Related Patterns

- [Command](../../Behavioral/Command/README.md) can represent the request object sent through a chain.
- [Mediator](../../Behavioral/Mediator/README.md) uses a central coordinator for peer interactions.

## Summary

Let each handler decide locally and make the chain order and unhandled outcome explicit.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Command](../Command/README.md) | [Observer](../Observer/README.md) |
