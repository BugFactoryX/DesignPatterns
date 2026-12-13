# Composite

## Pattern Overview

Get the byte size of a file, an inner directory, or the whole workspace through one contract.

**Category** [Structural](../README.md)

## Difficulty

🟡 **Intermediate**. Trace a recursive operation from a directory to its children.

## Prerequisites

Know how to put objects into a collection. A recursive operation repeats the same request for each nested group. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#composition-and-encapsulation).

## Intent

Treats files and directories uniformly in a recursive hierarchy.

## The Problem

Clients that maintain separate operations for files and directories must duplicate type checks as nesting grows.

## Real-World Analogy

A packed box can contain individual objects or smaller packed boxes. To find the combined weight, each inner box can report its own total using the same operation as a single object.

## Without the Pattern

A traversal can model a small, fixed hierarchy as separate collections.

```csharp
var looseFiles = new[] { new FileItem("app.txt", 300) };
var docsFiles = new[] { new FileItem("notes.txt", 120), new FileItem("guide.txt", 80) };
var size = looseFiles.Sum(file => file.SizeInBytes)
    + docsFiles.Sum(file => file.SizeInBytes);
```

## Why the Previous Solution Becomes a Problem

Separate lists for files and folders work when there is exactly one layer. Each additional level asks callers to know more about the tree and duplicate the accumulation logic.

## With the Pattern

`FileItem` and `DirectoryItem` expose `SizeInBytes` through `IFileSystemItem`. A file returns its own size, while a directory sums the sizes reported by its children. The 32-bit `int` result supports up to `int.MaxValue` bytes (2,147,483,647). A directory total above that limit throws `OverflowException` even when every child size is within range.

```csharp
IFileSystemItem root = new DirectoryItem("root",
    new FileItem("index.txt", 20),
    new DirectoryItem("docs", new FileItem("guide.txt", 80)));
var bytes = root.SizeInBytes;
```

[Full runnable example](CompositeExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class IFileSystemItem {
        <<interface>>
        +string Name
        +int SizeInBytes
    }
    class FileItem {
        +int SizeInBytes
    }
    class DirectoryItem {
        +int SizeInBytes
    }
    IFileSystemItem <|.. FileItem
    IFileSystemItem <|.. DirectoryItem
    DirectoryItem o-- "0..*" IFileSystemItem : children
```

## Pattern Participants

- [`IFileSystemItem`](IFileSystemItem.cs) defines the operation shared by leaves and groups.
- [`FileItem`](FileItem.cs) is a leaf with a fixed size.
- [`DirectoryItem`](DirectoryItem.cs) holds children and aggregates their sizes.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Composite/
├── IFileSystemItem.cs
├── FileItem.cs
├── DirectoryItem.cs
├── CompositeExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IFileSystemItem.cs`](IFileSystemItem.cs) | Component | Exposes a name and a size for both files and directories. | Gives clients one way to ask for a size. |
| [`FileItem.cs`](FileItem.cs) | Leaf | Stores one validated file size. | Provides the simplest term in the recursive sum. |
| [`DirectoryItem.cs`](DirectoryItem.cs) | Composite | Owns a read-only list of child items and sums their sizes. | Lets another directory contain this group through the same component interface. |
| [`CompositeExample.cs`](CompositeExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IFileSystemItem.cs`](IFileSystemItem.cs) and [`FileItem.cs`](FileItem.cs), then read the remaining roles in table order. Read [`CompositeExample.cs`](CompositeExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Composite
```

1. The runner creates a `FileItem` for `notes.txt` and places it beside `guide.txt` in the `docs` directory.
2. It adds `docs` and a separate application file to `workspace`. The root is exposed through `IFileSystemItem`.
3. Reading a directory's `SizeInBytes` asks each child for its size. Nested directories use the same rule, producing 120 bytes for the file, 200 for `docs`, and 500 for `workspace`.

## Expected Output

```text
Scenario: File and directory sizes
notes.txt: 120 bytes
docs: 200 bytes
workspace: 500 bytes
```

## Unit Tests Explained

[Open CompositeTests.cs](../../../../../tests/DesignPatterns.Tests/Structural/CompositeTests.cs) to see what the example guarantees. The boundary tests cover a nested directory total of exactly `int.MaxValue` and a total one byte over the limit.

- `DirectoryAggregatesFilesAndNestedDirectories` checks accumulation across multiple levels.
- `EmptyDirectoryHasZeroSize` checks the base case for a directory with no children.
- `DirectoryOwnsItsChildList` checks that changes to the caller's original array do not change the stored tree.

## When to Use

Use Composite for a part-whole tree whose leaves and groups support a common operation.

## When Not to Use

Use a flat list for a collection with no nested groups.

## Advantages

A client gets a subtree size without a separate traversal.

## Disadvantages

The common interface suits operations shared by leaves and groups. This size calculation visits every descendant each time.

## Real-World Use Cases

File trees, nested UI layouts, and grouped graphic objects.

## Common Beginner Mistakes

Allowing cycles in a mutable composite can turn a recursive operation into unbounded recursion.

## Practical Exercise

Add an imagined `images` subdirectory containing one 50-byte file under `docs`. Work out the new reported sizes for `docs` and `workspace` before writing the constructor calls.

## Related Patterns

- [Decorator](../../Structural/Decorator/README.md) wraps a single object to add behavior.
- [Visitor](../../Behavioral/Visitor/README.md) can perform operations across several node types.

## Summary

Put the shared operation on the component contract and let each group recurse through its children.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Structural](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Singleton](../../Creational/Singleton/README.md) | [Bridge](../Bridge/README.md) |
