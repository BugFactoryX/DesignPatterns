# Memento

## Pattern Overview

The editor saves both its text and its cursor, then restores them through a caretaker.

**Category** [Behavioral](../README.md)

## Difficulty

🔴 **Advanced**. Follow the separation between saved state, the editor, and the history.

## Prerequisites

Understand why a class protects its internal fields. Read Command first to compare undoing operations with restoring saved state. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#composition-and-encapsulation).

## Intent

Captures editor state as an opaque snapshot that can be restored later.

## The Problem

External history code that reads and rebuilds individual properties becomes coupled to the editor's state representation.

## Real-World Analogy

A game checkpoint stores the position and progress of one game in a sealed save slot. The player can pick that slot later without understanding or editing all the data inside it.

## Without the Pattern

A caller can remember every current field.

```csharp
var savedText = editor.Text;
var savedCursor = editor.Cursor;
editor.ReplaceText("Rewritten draft");
editor.ReplaceText(savedText);
editor.MoveCursorTo(savedCursor);
```

## Why the Previous Solution Becomes a Problem

The direct approach works when a caller knows every state field. Adding a selection or another editing setting would force every snapshot caller to change, and restoring one value without the others could leave an inconsistent editor.

## With the Pattern

`Editor` creates and reads a private snapshot through `IEditorMemento`. `EditorHistory` manages the snapshot stack while the editor controls what save and restore mean. A snapshot's string representation is its type name. `ReplaceText` rejects a null argument before changing the editor. An empty string clears the text and resets the cursor to zero.

```csharp
var editor = new Editor();
editor.ReplaceText("First draft");
editor.MoveCursorTo(5);
var history = new EditorHistory(editor);
history.Save();
editor.ReplaceText("Rewritten draft");
if (!history.RestoreLatest())
{
    throw new InvalidOperationException("No snapshot was available to restore.");
}
```

[Full runnable example](MementoExample.cs)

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

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Memento/
├── IEditorMemento.cs
├── Editor.cs
├── EditorHistory.cs
├── MementoExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IEditorMemento.cs`](IEditorMemento.cs) | Memento contract | Provides the opaque handle passed between editor and history. | Lets the history keep snapshots without exposing snapshot internals. |
| [`Editor.cs`](Editor.cs) | Originator | Creates a private snapshot and restores validated text and cursor values. | Keeps the saved representation and owner check inside the object that owns the state. |
| [`EditorHistory.cs`](EditorHistory.cs) | Caretaker | Pushes snapshots and requests restoration from the editor. | Owns history order without learning the editor's saved fields. |
| [`MementoExample.cs`](MementoExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IEditorMemento.cs`](IEditorMemento.cs) and [`Editor.cs`](Editor.cs), then read the remaining roles in table order. Read [`MementoExample.cs`](MementoExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Memento
```

1. The runner sets the editor text to `First draft`, moves the cursor to 5, and calls `EditorHistory.Save()`.
2. The history pushes the opaque snapshot provided by `Editor.Save()`. Replacing the text moves the active cursor to the end of the rewritten draft.
3. `RestoreLatest()` asks the editor to validate and restore the saved snapshot. The editor restores both values, and the history drops the restored snapshot after success.

The caretaker passes the snapshot back to its owner to restore it.

```mermaid
sequenceDiagram
    participant Example as MementoExample
    participant History as EditorHistory
    participant Editor
    Example->>History: Save()
    History->>Editor: Save()
    Editor-->>History: IEditorMemento
    Example->>Editor: ReplaceText(rewritten draft)
    Example->>History: RestoreLatest()
    History->>Editor: Restore(memento)
    History-->>Example: true
```

## Expected Output

```text
Scenario: Editor state restoration
Before restore: Rewritten draft (cursor 15)
After restore: First draft (cursor 5)
```

## Unit Tests Explained

[Open MementoTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/MementoTests.cs) to see what the example guarantees.

- `RestoreRecoversBothTextAndCursor` checks that the two values are restored together.
- `SnapshotCannotRestoreADifferentEditor` checks that the originator rejects snapshots owned by another editor.
- `SnapshotStringConcealsTheSavedTextAndCursor` checks the opaque handle's string representation.
- The text replacement tests verify that null preserves the editor's state and an empty string clears the text and cursor.
- `EmptyHistoryHasNothingToRestore` checks the empty history's return value.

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

## Common Beginner Mistakes

Putting mutable state directly in a snapshot can cause later edits to change the saved value.

## Practical Exercise

Plan two saves with different text and cursor positions. Predict what two `RestoreLatest()` calls return and the two editor states that appear, without trying to open a memento object.

## Related Patterns

- [Command](../../Behavioral/Command/README.md) represents each request and can use a memento when a reverse edit is impractical.
- [Prototype](../../Creational/Prototype/README.md) copies an object to create a second independently editable instance.

## Summary

Save the full invariant-preserving state inside the originator and pass an opaque handle to history.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [State](../State/README.md) | [Interpreter](../Interpreter/README.md) |
