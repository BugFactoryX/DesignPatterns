# Chain of Responsibility

## Overview

Expenses move from a team lead to a manager and then to a director until an approval limit covers the amount.

## Category

[Behavioral](../README.md)

## Difficulty

**Intermediate**. Trace how a request advances and how the chain can decline it.

## Intent

Passes an approval request along linked handlers until one can decide.

## Problem

If clients decide the destination, each client needs to know the current approval rules and order.

## Without the Pattern

A single conditional is compact for a fixed approval ladder. Every change to the routing rules edits the central decision.

```csharp
string? approver = amount switch
{
    <= 100m => "Team Lead",
    <= 1000m => "Manager",
    <= 5000m => "Director",
    _ => null
};
```

## Solution

Each ApprovalHandler has a limit and an optional successor. It either handles the amount or forwards it. A request past the final limit returns no approver.

## UML Class Diagram

```mermaid
classDiagram
    class ApprovalHandler {
        +Approve(decimal amount) string
    }
    ApprovalHandler --> "0..1" ApprovalHandler : next
```

## Pattern Participants

- [`ApprovalHandler`](ApprovalHandler.cs) represents one responsibility level. Its successor represents the next level.
- [`ChainOfResponsibilityExample`](ChainOfResponsibilityExample.cs) creates and runs the scenario.

## Folder Structure

```text
ChainOfResponsibility/
├── ApprovalHandler.cs
├── ChainOfResponsibilityExample.cs
└── README.md
```

## Implementation

Compose the chain in priority order and send the request to its head.

```csharp
var manager = new ApprovalHandler("Manager", 1000m);
var teamLead = new ApprovalHandler("Team Lead", 100m, manager);
var approver = teamLead.Approve(450m);
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run "Chain of Responsibility"
```

## Expected Output

```text
Scenario: Expense approvals
80 EUR: Approved by Team Lead
450 EUR: Approved by Manager
2500 EUR: Approved by Director
8000 EUR: No handler can approve
```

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

## Common Mistakes

Placing a high-limit handler first bypasses narrower handlers, because the first eligible handler wins.

## Related Patterns

- [Command](../../Behavioral/Command/README.md) can represent the request object sent through a chain.
- [Mediator](../../Behavioral/Mediator/README.md) uses a central coordinator for peer interactions.

## Summary

Let each handler decide locally and make the chain order and unhandled outcome explicit.
