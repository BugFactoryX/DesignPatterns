# Proxy

## Overview

A stand-in loads a small in-memory image on demand and serves two displays with one load.

## Category

[Structural](../README.md)

## Difficulty

**Beginner**. Follow when the wrapped image is actually created.

## Intent

Uses an image stand-in to defer loading until the first display.

## Problem

Eagerly creating every image in a gallery consumes work and memory even when only a few images are opened.

## Without the Pattern

Creating the image immediately is convenient for a single image. A gallery that performs this for each entry pays all the load costs at startup.

```csharp
IImage image = new BitmapImage("Mountain", ReadPixels());
ShowThumbnailLater(image);
```

## Solution

ImageProxy implements IImage. It wraps an image factory in `Lazy<IImage>` and forwards Display to the initialized result.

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
- [`ProxyExample`](ProxyExample.cs) creates and runs the scenario.

## Folder Structure

```text
Proxy/
├── IImage.cs
├── BitmapImage.cs
├── ImageProxy.cs
├── ProxyExample.cs
└── README.md
```

## Implementation

The image factory is called on the first Display. The example uses an in-memory image so the same sequence works offline.

```csharp
IImage image = new ImageProxy(() => new BitmapImage("Mountain", "pixels"));
var rendered = image.Display();
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Proxy
```

## Expected Output

```text
Scenario: Lazy-loaded image
Loads before display: 0
Mountain: /\_/\
Mountain: /\_/\
Loads after two displays: 1
```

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

## Common Mistakes

Creating the real image before constructing the proxy prevents lazy loading.

## Related Patterns

- [Decorator](../../Structural/Decorator/README.md) adds stackable behavior through the component contract.
- [Adapter](../../Structural/Adapter/README.md) changes the interface a caller sees.

## Summary

Place the loading policy behind the same contract as the real image.
