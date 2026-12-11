# Mediator

## Overview

Three participants send and receive messages through a room owned by the application.

## Category

[Behavioral](../README.md)

## Difficulty

**Intermediate**. Follow routing decisions through a shared coordinator.

## Intent

Routes messages through a chat room so participants can communicate without peer dependencies.

## Problem

If participants keep lists of peers, joining a room or changing its routing policy requires edits across participants.

## Without the Pattern

A small chat can call each receiver directly. The sender then needs the current room membership.

```csharp
bobInbox.Add("Alice: Hello, room!");
carolInbox.Add("Alice: Hello, room!");
```

## Solution

ChatMember sends to IChatMediator. ChatRoom stores a list of members and checks that the sending object belongs to the room before delivering the message to the other members. Joining requires a unique name, compared without regard to case. Peers depend on the mediator contract for sending.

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
- [`MediatorExample`](MediatorExample.cs) creates and runs the scenario.

## Folder Structure

```text
Mediator/
├── IChatMediator.cs
├── ChatMember.cs
├── ChatRoom.cs
├── MediatorExample.cs
└── README.md
```

## Implementation

Join through the coordinator. Send a message through a member to have the room decide the recipients.

```csharp
var room = new ChatRoom();
var alice = room.Join("Alice");
var bob = room.Join("Bob");
alice.Send("Hello, room!");
var message = bob.Messages[0];
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Mediator
```

## Expected Output

```text
Scenario: Chat room communication
Alice received: Bob: Welcome, Alice!
Bob received: Alice: Hello, room!
Carol received: Alice: Hello, room!
Carol received: Bob: Welcome, Alice!
```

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

## Common Mistakes

Having members send to each other directly reintroduces the peer references the mediator was intended to remove.

## Related Patterns

- [Observer](../../Behavioral/Observer/README.md) fans out changes from a subject to subscribers.
- [Facade](../../Structural/Facade/README.md) offers a task-level interface to subsystem callers.

## Summary

Place peer interaction rules where membership and routing can be managed together.
