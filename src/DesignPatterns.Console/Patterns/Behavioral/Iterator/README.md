# Iterator

## Pattern Overview

Enumerate a playlist in order and start another traversal from the first track.

**Category** [Behavioral](../README.md)

## Difficulty

🟡 **Intermediate**. Track the cursor before, during, and after enumeration.

## Prerequisites

Know how to use `foreach` on a collection. In this example `IEnumerable<string>` makes cursors and `IEnumerator<string>` advances one cursor. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Traverses a playlist through independent cursors that hide the underlying collection.

## The Problem

An index-based caller depends on the way tracks are stored and has to manage traversal state itself.

## Real-World Analogy

Two listeners can each start the same playlist and keep separate bookmarks. Moving one bookmark to the next track leaves the other listener where they were.

## Without the Pattern

Loop over an exposed array with an index.

```csharp
var tracks = new[] { "Intro", "Main Theme", "Finale" };
for (var index = 0; index < tracks.Length; index++)
{
    Console.WriteLine(tracks[index]);
}
```

## Why the Previous Solution Becomes a Problem

A raw array is simple when consumers only need its index and length. When the collection's representation changes or two callers need separate progress, duplicating traversal outside the collection becomes awkward.

## With the Pattern

`Playlist` owns an ordered snapshot of its input. Each call to `GetEnumerator()` returns a separate `PlaylistIterator` that records its own position.

```csharp
var playlist = new Playlist(["Intro", "Main Theme", "Finale"]);
using var cursor = playlist.GetEnumerator();
if (cursor.MoveNext())
{
    Console.WriteLine(cursor.Current);
}
```

[Full runnable example](IteratorExample.cs)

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

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Iterator/
├── Playlist.cs
├── PlaylistIterator.cs
├── IteratorExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`Playlist.cs`](Playlist.cs) | Aggregate | Owns the ordered tracks and creates an `IEnumerator<string>` on demand. | Controls collection ownership while letting consumers traverse it. |
| [`PlaylistIterator.cs`](PlaylistIterator.cs) | Concrete iterator | Tracks one cursor and exposes `MoveNext()`, `Current`, and `Reset()`. | Keeps per-traversal progress separate from the shared playlist. |
| [`IteratorExample.cs`](IteratorExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`Playlist.cs`](Playlist.cs) and [`PlaylistIterator.cs`](PlaylistIterator.cs). Read [`IteratorExample.cs`](IteratorExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Iterator
```

1. The runner builds a playlist with Intro, Main Theme, and Finale. Entering `foreach` obtains a fresh iterator from the playlist.
2. The loop advances the iterator with `MoveNext()` and reads `Current` while it reports a valid position.
3. The runner explicitly obtains a second enumerator, advances it once, and prints Intro again. The second cursor begins independently of the completed first traversal.

## Expected Output

```text
Scenario: Custom playlist traversal
Track: Intro
Track: Main Theme
Track: Finale
First track from a new iterator: Intro
```

## Unit Tests Explained

[Open IteratorTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/IteratorTests.cs) to see what the example guarantees.

- `ForeachVisitsTracksInOriginalOrder` checks the resulting sequence.
- `SeparateIteratorsHaveIndependentCursors` verifies independent progress on the same playlist.
- `CurrentRequiresAnIteratorPositionedOnATrack` checks the cursor boundary before the first track and after the end.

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

## Common Beginner Mistakes

Sharing a cursor between enumerations makes a second caller change the position seen by the first.

## Practical Exercise

Imagine reading only the first two tracks with one cursor. Create a second cursor in a short caller snippet and predict what each cursor returns after its next successful `MoveNext()`.

## Related Patterns

- [Composite](../../Structural/Composite/README.md) can expose a traversal through an iterator.
- [Visitor](../../Behavioral/Visitor/README.md) can apply operations to the objects reached by a traversal.

## Summary

Give each caller an independent traversal cursor and keep storage private.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Flyweight](../../Structural/Flyweight/README.md) | [Template Method](../TemplateMethod/README.md) |
