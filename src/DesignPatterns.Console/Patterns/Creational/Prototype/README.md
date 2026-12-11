# Prototype

## Overview

Duplicate an existing draft and revise the copy independently.

## Category

[Creational](../README.md)

## Difficulty

**Beginner**. Follow the ownership of a copied list.

## Intent

Creates a new document by copying an existing document and its paragraphs.

## Problem

A caller that recreates a configured document manually must know which properties and nested state to copy.

## Without the Pattern

A caller can construct a new document from the exposed fields. This repeats the copy policy at every call site.

```csharp
var revised = new Document(draft.Title, draft.Paragraphs);
revised.AddParagraph("Revised conclusion");
```

## Solution

Move copying into Document.Clone. The constructor creates a separate paragraph list. Immutable strings can safely be shared by both lists.

## UML Class Diagram

```mermaid
classDiagram
    class Document {
        +string Title
        +AddParagraph(string paragraph)
        +Clone() Document
    }
    Document ..> Document : creates independent copy
```

## Pattern Participants

- [`Document`](Document.cs) owns the mutable paragraph list and defines its copy policy.
- [`PrototypeExample`](PrototypeExample.cs) creates and runs the scenario.

## Folder Structure

```text
Prototype/
├── Document.cs
├── PrototypeExample.cs
└── README.md
```

## Implementation

Clone copies the current configuration. Edits then affect the paragraph list on the selected document.

```csharp
var revised = draft.Clone();
revised.AddParagraph("Revised conclusion");
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Prototype
```

## Expected Output

```text
Scenario: Document cloning
Original: Draft | Introduction
Clone: Draft | Introduction, Revised conclusion
```

## When to Use

Use Prototype when a configured instance is a more useful starting point than a set of constructor arguments.

## When Not to Use

Use a constructor or a record copy for a small value whose members are immutable.

## Advantages

Changes to the copy policy stay with the type and preserve the original's configuration.

## Disadvantages

Nested mutable objects require explicit ownership rules and can make deep copying expensive.

## Real-World Use Cases

Report templates, edited document variants, and reusable configuration profiles.

## Common Mistakes

A shallow copy of the list reference shares later edits. If the element type becomes mutable, a new list alone also leaves both documents sharing those elements.

## Related Patterns

- [Builder](../../Creational/Builder/README.md) assembles an object from a series of configuration steps.
- [Memento](../../Behavioral/Memento/README.md) captures state for restoration later.

## Summary

Let the object copy itself and make the mutable parts of the copy independent.
