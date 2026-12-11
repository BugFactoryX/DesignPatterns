# Mediator

## Pattern Overview

Three participants send and receive messages through a room owned by the application.

**Category** [Behavioral](../README.md)

## Difficulty

🟡 **Intermediate**. Follow routing decisions through a shared coordinator.

## Prerequisites

Know how an object can depend on one contract. Observer provides a useful comparison between broadcasting changes and routing requests. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Routes messages through a chat room so participants can communicate without peer dependencies.

## The Problem

If participants keep lists of peers, joining a room or changing its routing policy requires edits across participants.

## Real-World Analogy

At a meeting, a moderator knows who is present and decides who should hear a question. Each attendee can speak through the moderator without managing the room's membership.

## Without the Pattern

A small chat can call each receiver directly.

```csharp
bobInbox.Add("Alice: Hello, room!");
carolInbox.Add("Alice: Hello, room!");
```

## Why the Previous Solution Becomes a Problem

Sending directly to a few peers can be simple. In a room that changes membership, every sender must keep recipient lists in sync and apply the same rule for excluding itself.

## With the Pattern

Peers call `IChatMediator.Send()` through their `ChatMember`. `ChatRoom` owns membership and decides where the message goes, while each member owns its own inbox.

```csharp
var room = new ChatRoom();
var alice = room.Join("Alice");
var bob = room.Join("Bob");
alice.Send("Hello, room!");
var message = bob.Messages[0];
```

[Full runnable example](MediatorExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class IChatMediator {
        <<interface>>
        +Send(ChatMember sender, string text)
    }
    class ChatRoom {
        +Join(string name) ChatMember
        +Send(ChatMember sender, string text)
    }
    class ChatMember {
        +Send(string text)
        ~Receive(string sender, string text)
    }
    IChatMediator <|.. ChatRoom
    ChatRoom o-- "0..*" ChatMember : members
    ChatMember --> IChatMediator : sends through
```

## Pattern Participants

- [`IChatMediator`](IChatMediator.cs) defines how a peer requests delivery.
- [`ChatRoom`](ChatRoom.cs) owns membership and routing.
- [`ChatMember`](ChatMember.cs) sends through the mediator and stores its inbox.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Mediator/
├── IChatMediator.cs
├── ChatMember.cs
├── ChatRoom.cs
├── MediatorExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IChatMediator.cs`](IChatMediator.cs) | Mediator contract | Accepts a sender and message for routing. | Lets a peer request delivery without knowing the room implementation. |
| [`ChatRoom.cs`](ChatRoom.cs) | Concrete mediator | Validates membership and delivers messages to the other members. | Owns communication rules that would otherwise be repeated by peers. |
| [`ChatMember.cs`](ChatMember.cs) | Colleague | Routes outgoing messages through the mediator and stores its inbox. | Keeps participant state local while letting the room coordinate delivery. |
| [`MediatorExample.cs`](MediatorExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IChatMediator.cs`](IChatMediator.cs) and [`ChatRoom.cs`](ChatRoom.cs), then read the remaining roles in table order. Read [`MediatorExample.cs`](MediatorExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Mediator
```

1. The runner creates a `ChatRoom` and joins Alice, Bob, and Carol. The room attaches itself as the mediator of each member.
2. Alice and then Bob call `Send()`. Their member objects forward the requests to the room, which checks membership and delivers to every other member.
3. The runner reads each inbox. Alice sees Bob's message, Bob sees Alice's, and Carol sees both.

## Expected Output

```text
Scenario: Chat room communication
Alice received: Bob: Welcome, Alice!
Bob received: Alice: Hello, room!
Carol received: Alice: Hello, room!
Carol received: Bob: Welcome, Alice!
```

## Unit Tests Explained

[Open MediatorTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/MediatorTests.cs) to see what the example guarantees.

- `TheRoomRoutesToOtherParticipantsAndSkipsTheSender` checks the inboxes and the exclusion rule.
- `AParticipantFromAnotherRoomCannotSendThroughThisRoom` checks that the routing boundary rejects an outsider.

## When to Use

Use a mediator when several peer types communicate and their interaction rules change together.

## When Not to Use

Use a direct dependency for a stable interaction between two known objects.

## Advantages

A member can interact with unknown peers while routing remains testable in one object.

## Disadvantages

A room with many unrelated policies can become a large coordinator.

## Real-World Use Cases

Chat rooms, coordinated dialog controls, and local routing between components.

## Common Beginner Mistakes

Having members send to each other directly reintroduces the peer references the mediator was intended to remove.

## Practical Exercise

Add an imagined fourth member before Alice sends. Predict the four inboxes. Then decide which file would own a future rule for direct messages and explain why.

## Related Patterns

- [Observer](../../Behavioral/Observer/README.md) fans out changes from a subject to subscribers.
- [Facade](../../Structural/Facade/README.md) offers a task-level interface to subsystem callers.

## Summary

Place peer interaction rules where membership and routing can be managed together.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Observer](../Observer/README.md) | [State](../State/README.md) |
