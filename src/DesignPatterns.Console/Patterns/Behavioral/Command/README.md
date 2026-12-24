# Command

## Pattern Overview

An editor executes two append requests and undoes the most recent request.

**Category** [Behavioral](../README.md)

## Difficulty

🟡 **Intermediate**. Follow a request from its invoker to the editor and back through undo.

## Prerequisites

Know how an interface defines methods for several actions. Familiarity with a stack helps explain why the last executed action is undone first. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Represents editor actions as objects that can be executed and undone.

## The Problem

Buttons that edit the buffer directly leave no uniform representation for keeping an undo history.

## Real-World Analogy

A secretary can take written instructions for document edits. Each note records an operation and enough context to reverse it. To walk back the edit history, the secretary reads the latest completed note first.

## Without the Pattern

Call the receiver directly if edits rarely need to be replayed or undone.

```csharp
buffer.Append("Hello");
buffer.Append(", patterns!");
```

## Why the Previous Solution Becomes a Problem

Direct method calls are enough when edits take effect immediately and never need to be recorded. Once undo is required, the caller must remember the exact edit and check whether it can still be reversed safely.

## With the Pattern

`AppendTextCommand` binds the text and target buffer into an object. `CommandHistory` operates on the command interface, which lets it store and reverse edits without knowing their details. The buffer rejects null text before an append or removal can change state or enter the history. The history rejects a nested execution or undo on the same instance while a command is running. This keeps the command being undone at the top of the stack and permits a retry after failure.

```csharp
var buffer = new TextBuffer();
var history = new CommandHistory();
history.Execute(new AppendTextCommand(buffer, "Hello"));
if (!history.Undo())
{
    throw new InvalidOperationException("No command was available to undo.");
}
```

[Full runnable example](CommandExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class IEditorCommand {
        <<interface>>
        +Execute()
        +Undo()
    }
    class AppendTextCommand {
        +Execute()
        +Undo()
    }
    class TextBuffer {
        +Append(string text)
        +RemoveAppendedText(int start, string expectedText)
    }
    class CommandHistory {
        +Execute(IEditorCommand command)
        +Undo() bool
    }
    IEditorCommand <|.. AppendTextCommand
    AppendTextCommand --> TextBuffer : edits
    CommandHistory o-- IEditorCommand : records
```

## Pattern Participants

- [`IEditorCommand`](IEditorCommand.cs) defines the request contract.
- [`AppendTextCommand`](AppendTextCommand.cs) executes and reverses one bound edit.
- [`TextBuffer`](TextBuffer.cs) receives text operations and checks the boundary of the edit.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Command/
├── IEditorCommand.cs
├── TextBuffer.cs
├── AppendTextCommand.cs
├── CommandHistory.cs
├── CommandExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IEditorCommand.cs`](IEditorCommand.cs) | Command contract | Defines `Execute()` and `Undo()`. | Gives the history a shared interface for recording and reversing actions. |
| [`TextBuffer.cs`](TextBuffer.cs) | Receiver | Owns the text and verifies the trailing segment during removal. | Keeps mutation and validation with the object being edited. |
| [`AppendTextCommand.cs`](AppendTextCommand.cs) | Concrete command | Binds the buffer and text, remembers the edit start, and reverses the append. | Carries the data required to replay or undo the request. |
| [`CommandHistory.cs`](CommandHistory.cs) | Invoker | Executes and records successful commands, then undoes the most recent one. | Separates undo order from the buffer and the details of individual edits. |
| [`CommandExample.cs`](CommandExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IEditorCommand.cs`](IEditorCommand.cs) and [`TextBuffer.cs`](TextBuffer.cs), then read the remaining roles in table order. Read [`CommandExample.cs`](CommandExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Command
```

1. The runner constructs a `TextBuffer` and a `CommandHistory`, then creates separate `AppendTextCommand` objects for `Hello` and `, patterns!`.
2. `CommandHistory.Execute()` calls each command. A command remembers the start of its edit, appends the text, and is pushed after success.
3. `CommandHistory.Undo()` asks the latest command to reverse itself. The buffer checks the expected trailing text before trimming it. The history removes the command only after a successful undo.

The final append is the only one undone in the demonstration.

```mermaid
sequenceDiagram
    participant Example as CommandExample
    participant History as CommandHistory
    participant Edit as AppendTextCommand (second edit)
    participant Buffer as TextBuffer
    Note over Buffer: The first append has already written Hello
    Example->>History: Execute(second command)
    History->>Edit: Execute()
    Edit->>Buffer: Append(text)
    Example->>History: Undo()
    History->>Edit: Undo()
    Edit->>Buffer: RemoveAppendedText(start, expectedText)
    History-->>Example: true
```

## Expected Output

```text
Scenario: Undoable text edits
After two commands: Hello, patterns!
After undo: Hello
```

## Unit Tests Explained

[Open CommandTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/CommandTests.cs) to see what the example guarantees.

- `CommandsUndoInReverseExecutionOrder` verifies the stack behavior.
- `UndoRejectsAnOutOfOrderEditWithoutLosingHistory` checks that an invalid reversal preserves the stored history.
- `ACommandCannotBeRecordedTwiceWithoutUndo` checks that the same already executed append cannot be applied twice.
- `UndoRejectsNestedExecutionAndKeepsTheOriginalCommandForRetry` and `ExecutionRejectsNestedUndoWithoutRemovingAnEarlierEdit` check that nested operations preserve the history.
- `MissingCommandLeavesHistoryAvailable` verifies that the history rejects a null command.
- `NullTextDoesNotCreateAnUndoableEdit` and `RemovingNullExpectedTextIsRejected` check that invalid text leaves the buffer and undo history intact.

## When to Use

Use Command when requests need to be logged, queued, or reversed uniformly.

## When Not to Use

Call the receiver directly for a simple operation with no history or delayed execution.

## Advantages

The invoker can handle different edits through one contract while each command owns its parameters.

## Disadvantages

Undo needs a deliberate reversal policy. Retaining past commands also retains their parameters and references.

## Real-World Use Cases

Editor undo, user action recording, and deferred job execution.

## Common Beginner Mistakes

Undoing without checking order can remove unrelated text. Dropping history before a successful undo also prevents a retry.

## Practical Exercise

Trace the buffer and history after three appends followed by two undo operations. As a follow-up, sketch what a reversible delete command would need to remember.

## Related Patterns

- [Memento](../../Behavioral/Memento/README.md) captures state when undo requires a snapshot.
- [Strategy](../../Behavioral/Strategy/README.md) supplies an algorithm that can be reused across requests.

## Summary

Represent a particular request as an object when its lifecycle matters.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Template Method](../TemplateMethod/README.md) | [Chain of Responsibility](../ChainOfResponsibility/README.md) |
