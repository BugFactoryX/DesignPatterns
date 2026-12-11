# Composite

## Overview

Get the byte size of a file, an inner directory, or the whole workspace through one contract.

## Category

[Structural](../README.md)

## Difficulty

**Intermediate**. Trace a recursive operation from a directory to its children.

## Intent

Treats files and directories uniformly in a recursive hierarchy.

## Problem

Clients that maintain separate operations for files and directories must duplicate type checks as nesting grows.

## Without the Pattern

A traversal can model a small, fixed hierarchy as separate collections. Deeper levels require new traversal logic or a different representation.

```csharp
var size = looseFiles.Sum(file => file.SizeInBytes)
    + folders.Sum(folder => folder.Files.Sum(file => file.SizeInBytes));
```

## Solution

A file returns its own byte count. A directory contains components of the same interface and sums the size of each child. A child directory performs the same operation recursively.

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
- [`CompositeExample`](CompositeExample.cs) creates and runs the scenario.

## Folder Structure

```text
Composite/
├── IFileSystemItem.cs
├── FileItem.cs
├── DirectoryItem.cs
├── CompositeExample.cs
└── README.md
```

## Implementation

Build subtrees from the bottom up. Both the root and its nested items expose the same size property.

```csharp
IFileSystemItem root = new DirectoryItem("root",
    new FileItem("index.txt", 20),
    new DirectoryItem("docs", new FileItem("guide.txt", 80)));
var bytes = root.SizeInBytes;
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Composite
```

## Expected Output

```text
Scenario: File and directory sizes
notes.txt: 120 bytes
docs: 200 bytes
workspace: 500 bytes
```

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

## Common Mistakes

Allowing cycles in a mutable composite can turn a recursive operation into unbounded recursion.

## Related Patterns

- [Decorator](../../Structural/Decorator/README.md) wraps a single object to add behavior.
- [Visitor](../../Behavioral/Visitor/README.md) can perform operations across several node types.

## Summary

Put the shared operation on the component contract and let each group recurse through its children.
