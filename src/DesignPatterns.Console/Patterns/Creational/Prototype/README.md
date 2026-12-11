# Prototype

## Pattern Overview

Duplicate an existing draft and revise the copy independently.

**Category** [Creational](../README.md)

## Difficulty

🟢 **Beginner**. Follow the ownership of a copied list.

## Prerequisites

Know the difference between copying a collection and giving two variables references to the same mutable collection. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#composition-and-encapsulation).

## Intent

Creates a new document by copying an existing document and its paragraphs.

## The Problem

A caller that recreates a configured document manually must know which properties and nested state to copy.

## Real-World Analogy

Duplicate a document before editing a new conclusion. The copy starts with your existing text, and editing its paragraph list leaves the original draft available.

## Without the Pattern

A caller can construct a new document from the exposed fields.

```csharp
var revised = new Document(draft.Title, draft.Paragraphs);
revised.AddParagraph("Revised conclusion");
```

## Why the Previous Solution Becomes a Problem

Copying the known fields at one call site is straightforward. Repeating the construction at several call sites makes each caller responsible for preserving the right data and creating an independent collection.

## With the Pattern

`Document` is both the object being copied and the owner of the copy policy. `Clone()` passes the existing values to a constructor that copies the paragraph collection.

```csharp
var draft = new Document("Draft", ["Introduction"]);
var revised = draft.Clone();
revised.AddParagraph("Revised conclusion");
```

[Full runnable example](PrototypeExample.cs)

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

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Prototype/
├── Document.cs
├── PrototypeExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`Document.cs`](Document.cs) | Prototype | Owns the paragraph list, supplies a read-only view, and implements `Clone()`. | Centralizes which data is copied and protects the independence of the two documents. |
| [`PrototypeExample.cs`](PrototypeExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`Document.cs`](Document.cs). Read [`PrototypeExample.cs`](PrototypeExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Prototype
```

1. The runner creates a `Document` called Draft with one paragraph.
2. It calls `Clone()` to construct a second document with the same title and paragraph text.
3. It adds a conclusion to the clone and prints both documents. Only the clone's paragraph list contains the new conclusion.

## Expected Output

```text
Scenario: Document cloning
Original: Draft | Introduction
Clone: Draft | Introduction, Revised conclusion
```

## Unit Tests Explained

[Open PrototypeTests.cs](../../../../../tests/DesignPatterns.Tests/Creational/PrototypeTests.cs) to see what the example guarantees.

- `CloneCopiesExistingContentIntoASeparateDocument` checks that the copy starts with equivalent data and a distinct object.
- `EditsToEitherDocumentStayLocal` checks that either document can change independently after the copy.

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

## Common Beginner Mistakes

A shallow copy of the list reference shares later edits. If the element type becomes mutable, a new list alone also leaves both documents sharing those elements.

## Practical Exercise

Draft a two-paragraph document, duplicate it, and add a different paragraph to each version. Write the two lists you expect to see. Then consider what would change if a paragraph became a mutable object.

## Related Patterns

- [Builder](../../Creational/Builder/README.md) assembles an object from a series of configuration steps.
- [Memento](../../Behavioral/Memento/README.md) captures state for restoration later.

## Summary

Let the object copy itself and make the mutable parts of the copy independent.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Creational](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Builder](../Builder/README.md) | [Facade](../../Structural/Facade/README.md) |
