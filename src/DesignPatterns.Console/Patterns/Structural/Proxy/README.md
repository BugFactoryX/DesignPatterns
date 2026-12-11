# Proxy

## Pattern Overview

A stand-in loads a small in-memory image on demand and serves two displays with one load.

**Category** [Structural](../README.md)

## Difficulty

🟢 **Beginner**. Follow when the wrapped image is actually created.

## Prerequisites

Know how two classes can implement the same interface. The proxy also accepts a function that creates an image when called. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Uses an image stand-in to defer loading until the first display.

## The Problem

Eagerly creating every image in a gallery consumes work and memory even when only a few images are opened.

## Real-World Analogy

A photo album can show a lightweight placeholder for each picture. Opening one placeholder fetches the real picture on demand, while the gallery keeps the same layout.

## Without the Pattern

Creating the image immediately is convenient for a single image.

```csharp
IImage image = new BitmapImage("Mountain", "pixels");
// The BitmapImage is already initialized when Display is needed.
var thumbnail = image.Display();
```

## Why the Previous Solution Becomes a Problem

Creating the image immediately is convenient when it is certain to be needed. A gallery that creates all images upfront incurs their creation cost even for previews the user never opens.

## With the Pattern

`ImageProxy` implements `IImage` and stores a `Lazy<IImage>` built from the image factory. The first `Display()` initializes the real object, and subsequent calls use the same object.

```csharp
IImage image = new ImageProxy(() => new BitmapImage("Mountain", "pixels"));
var rendered = image.Display();
```

[Full runnable example](ProxyExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class IImage {
        <<interface>>
        +Display() string
    }
    class BitmapImage {
        +Display() string
    }
    class ImageProxy {
        +Display() string
    }
    IImage <|.. BitmapImage
    IImage <|.. ImageProxy
    ImageProxy --> IImage : loads and forwards
```

## Pattern Participants

- [`IImage`](IImage.cs) allows callers to display either subject.
- [`BitmapImage`](BitmapImage.cs) holds and displays the loaded image.
- [`ImageProxy`](ImageProxy.cs) controls when the subject is created and retains it.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Proxy/
├── IImage.cs
├── BitmapImage.cs
├── ImageProxy.cs
├── ProxyExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IImage.cs`](IImage.cs) | Subject contract | Defines `Display()` for callers. | Allows the real image and its stand-in to be used through the same type. |
| [`BitmapImage.cs`](BitmapImage.cs) | Real subject | Holds the sample image name and pixels and returns their display text. | Supplies the real behavior once it is needed. |
| [`ImageProxy.cs`](ImageProxy.cs) | Virtual proxy | Uses a `Lazy<IImage>` to create and cache the real subject on demand. | Controls when the image exists while preserving the original contract. |
| [`ProxyExample.cs`](ProxyExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IImage.cs`](IImage.cs) and [`BitmapImage.cs`](BitmapImage.cs), then read the remaining roles in table order. Read [`ProxyExample.cs`](ProxyExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Proxy
```

1. The runner passes `ImageProxy` a callback that increments a load counter and creates the in-memory `BitmapImage`. The counter is initially zero.
2. The first `Display()` invokes the callback and forwards the call to the newly created image.
3. The second `Display()` forwards to the cached image. The final count of one makes the lazy behavior visible.

## Expected Output

```text
Scenario: Lazy-loaded image
Loads before display: 0
Mountain: /\_/\
Mountain: /\_/\
Loads after two displays: 1
```

## Unit Tests Explained

[Open ProxyTests.cs](../../../../../tests/DesignPatterns.Tests/Structural/ProxyTests.cs) to see what the example guarantees.

- `ProxyDefersAndReusesImageCreation` checks the load counter before the first display and after repeated calls, along with the actual displayed result.

## When to Use

Use a virtual proxy when creation is expensive and some callers may never need the underlying object.

## When Not to Use

Create a cheap object directly when every caller needs it immediately.

## Advantages

Existing clients keep using IImage while loading moves to first access.

## Disadvantages

The first access bears the load time. `Lazy<T>` with a value factory also caches initialization exceptions, so retryable loading needs a separate policy.

## Real-World Use Cases

Gallery thumbnails, deferred documents, and controlled access to resource-heavy objects.

## Common Beginner Mistakes

Creating the real image before constructing the proxy prevents lazy loading.

## Practical Exercise

Imagine three independent image proxies and display only the second twice. Predict how many callbacks run in total, then explain why the result would differ if you used a single proxy for all three calls.

## Related Patterns

- [Decorator](../../Structural/Decorator/README.md) adds stackable behavior through the component contract.
- [Adapter](../../Structural/Adapter/README.md) changes the interface a caller sees.

## Summary

Place the loading policy behind the same contract as the real image.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Structural](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Decorator](../Decorator/README.md) | [Factory Method](../../Creational/FactoryMethod/README.md) |
