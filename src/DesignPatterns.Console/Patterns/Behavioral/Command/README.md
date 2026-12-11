# Command

## Overview

An editor executes two append requests and undoes the most recent request.

## Category

[Behavioral](../README.md)

## Difficulty

**Intermediate**. Follow a request from its invoker to the editor and back through undo.

## Intent

Represents editor actions as objects that can be executed and undone.

## Problem

Buttons that edit the buffer directly leave no uniform representation for keeping an undo history.

## Without the Pattern

Call the receiver directly if edits rarely need to be replayed or undone. Tracking each action's parameters then becomes the caller's responsibility.

```csharp
buffer.Append("Hello");
buffer.Append(", patterns!");
```

## Solution

AppendTextCommand binds a receiver and text to one request. It remembers the position needed to reverse the edit. CommandHistory invokes commands and keeps successful ones in reverse undo order.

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
- [`CommandHistory`](CommandHistory.cs) invokes requests and manages undo order.
- [`CommandExample`](CommandExample.cs) creates and runs the scenario.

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

## Implementation

Create a fresh command for each edit and send it to the invoker. An undo removes the most recent successful command.

```csharp
var history = new CommandHistory();
history.Execute(new AppendTextCommand(buffer, "Hello"));
if (!history.Undo())
{
    throw new InvalidOperationException("No command was available to undo.");
}
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Command
```

## Expected Output

```text
Scenario: Undoable text edits
After two commands: Hello, patterns!
After undo: Hello
```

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

## Common Mistakes

Undoing without checking order can remove unrelated text. Dropping history before a successful undo also prevents a retry.

## Related Patterns

- [Memento](../../Behavioral/Memento/README.md) captures state when undo requires a snapshot.
- [Strategy](../../Behavioral/Strategy/README.md) supplies an algorithm that can be reused across requests.

## Summary

Represent a particular request as an object when its lifecycle matters.
