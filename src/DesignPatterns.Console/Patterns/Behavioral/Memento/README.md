# Memento

## Overview

The editor saves both its text and its cursor, then restores them through a caretaker.

## Category

[Behavioral](../README.md)

## Difficulty

**Advanced**. Follow the separation between saved state, the editor, and the history.

## Intent

Captures editor state as an opaque snapshot that can be restored later.

## Problem

External history code that reads and rebuilds individual properties becomes coupled to the editor's state representation.

## Without the Pattern

A caller can remember every current field. New state fields then require changes wherever snapshots are saved or restored.

```csharp
var savedText = editor.Text;
var savedCursor = editor.Cursor;
editor.ReplaceText("Rewritten draft");
editor.ReplaceText(savedText);
editor.MoveCursorTo(savedCursor);
```

## Solution

Editor creates a private Snapshot behind IEditorMemento. EditorHistory stores this opaque handle. Only the originating editor reads the payload and restores its state.

## UML Class Diagram

```mermaid
classDiagram
    class IEditorMemento {
        <<interface>>
    }
    class Editor {
        +Save() IEditorMemento
        +Restore(IEditorMemento memento)
    }
    class Snapshot {
        +string Text
        +int Cursor
    }
    class EditorHistory {
        +Save()
        +RestoreLatest() bool
    }
    IEditorMemento <|.. Snapshot
    Editor ..> Snapshot : creates
    Snapshot --> Editor : owner
    EditorHistory --> Editor
    EditorHistory o-- IEditorMemento : stores
```

## Pattern Participants

- [`Editor`](Editor.cs) is the originator. Its private nested Snapshot stores text, cursor, and owner.
- [`IEditorMemento`](IEditorMemento.cs) is the opaque contract passed to the caretaker.
- [`EditorHistory`](EditorHistory.cs) keeps snapshots in restoration order.
- [`MementoExample`](MementoExample.cs) creates and runs the scenario.

## Folder Structure

```text
Memento/
├── IEditorMemento.cs
├── Editor.cs
├── EditorHistory.cs
├── MementoExample.cs
└── README.md
```

## Implementation

Save through the history, edit through the editor, and ask the history to restore the most recent snapshot.

```csharp
var history = new EditorHistory(editor);
history.Save();
editor.ReplaceText("Rewritten draft");
if (!history.RestoreLatest())
{
    throw new InvalidOperationException("No snapshot was available to restore.");
}
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Memento
```

## Expected Output

```text
Scenario: Editor state restoration
Before restore: Rewritten draft (cursor 15)
After restore: First draft (cursor 5)
```

## When to Use

Use Memento when a caller must undo or roll back state while the state model should remain encapsulated.

## When Not to Use

Use a small immutable domain value as state if the caller already owns and understands it.

## Advantages

The editor can add to its captured state without giving the caretaker extra responsibilities.

## Disadvantages

Keeping many snapshots retains memory. Each snapshot also retains its owner while the handle remains reachable.

## Real-World Use Cases

Editor checkpoints, game state snapshots, and multi-step configuration rollback.

## Common Mistakes

Putting mutable state directly in a snapshot can cause later edits to change the saved value.

## Related Patterns

- [Command](../../Behavioral/Command/README.md) represents each request and can use a memento when a reverse edit is impractical.
- [Prototype](../../Creational/Prototype/README.md) copies an object to create a second independently editable instance.

## Summary

Save the full invariant-preserving state inside the originator and pass an opaque handle to history.
