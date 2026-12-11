# Iterator

## Overview

Enumerate a playlist in order and start another traversal from the first track.

## Category

[Behavioral](../README.md)

## Difficulty

**Intermediate**. Track the cursor before, during, and after enumeration.

## Intent

Traverses a playlist through independent cursors that hide the underlying collection.

## Problem

An index-based caller depends on the way tracks are stored and has to manage traversal state itself.

## Without the Pattern

Loop over an exposed array with an index. Every call site has to understand the array and avoid invalid positions.

```csharp
for (var index = 0; index < tracks.Length; index++)
{
    Play(tracks[index]);
}
```

## Solution

Playlist owns the track sequence and returns a fresh PlaylistIterator for each traversal. The iterator stores a current position and implements the .NET enumerator protocol.

## UML Class Diagram

```mermaid
classDiagram
    class IEnumerable~string~ {
        <<interface>>
        +GetEnumerator() IEnumerator~string~
    }
    class IEnumerator~string~ {
        <<interface>>
        +string Current
        +MoveNext() bool
    }
    class Playlist {
        +GetEnumerator() IEnumerator~string~
    }
    class PlaylistIterator {
        +string Current
        +MoveNext() bool
        +Reset()
        +Dispose()
    }
    IEnumerable <|.. Playlist
    IEnumerator <|.. PlaylistIterator
    Playlist ..> PlaylistIterator : creates
```

## Pattern Participants

- [`Playlist`](Playlist.cs) owns an ordered copy of the input and implements `IEnumerable<string>`.
- [`PlaylistIterator`](PlaylistIterator.cs) implements `IEnumerator<string>` and tracks a cursor over that sequence.
- [`IteratorExample`](IteratorExample.cs) creates and runs the scenario.

## Folder Structure

```text
Iterator/
├── Playlist.cs
├── PlaylistIterator.cs
├── IteratorExample.cs
└── README.md
```

## Implementation

Use foreach to let C# handle the enumerator calls, or request a cursor explicitly to advance it one item at a time.

```csharp
using var cursor = playlist.GetEnumerator();
if (cursor.MoveNext())
{
    Play(cursor.Current);
}
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Iterator
```

## Expected Output

```text
Scenario: Custom playlist traversal
Track: Intro
Track: Main Theme
Track: Finale
First track from a new iterator: Intro
```

## When to Use

Use an iterator abstraction when callers need traversal without access to the collection's storage.

## When Not to Use

Delegate to an existing collection's iterator or use yield return when the traversal requires little custom state.

## Advantages

Each traversal has an isolated cursor and clients can use standard language and LINQ features.

## Disadvantages

A custom enumerator must implement boundary states, disposal, and reset semantics correctly.

## Real-World Use Cases

Paged results, tree traversal, and exposing an ordered view of private data.

## Common Mistakes

Sharing a cursor between enumerations makes a second caller change the position seen by the first.

## Related Patterns

- [Composite](../../Structural/Composite/README.md) can expose a traversal through an iterator.
- [Visitor](../../Behavioral/Visitor/README.md) can apply operations to the objects reached by a traversal.

## Summary

Give each caller an independent traversal cursor and keep storage private.
