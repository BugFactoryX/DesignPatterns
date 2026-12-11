# Facade

## Overview

A caller starts a movie with one operation that configures the projector, sound, and playback.

## Category

[Structural](../README.md)

## Difficulty

**Beginner**. Follow the sequence the facade applies to three devices.

## Intent

Coordinates home theater devices through a small task-oriented interface.

## Problem

Multiple callers must remember the same device ordering, configuration values, and shutdown sequence.

## Without the Pattern

A caller can configure every device itself. Another caller that needs the same workflow must repeat the sequence.

```csharp
projector.TurnOn();
projector.SelectInput("HDMI");
sound.TurnOn();
sound.SetVolume(25);
player.Play("Matinee");
```

## Solution

HomeTheater receives the three subsystem objects and coordinates their existing operations behind StartMovie and EndMovie.

## UML Class Diagram

```mermaid
classDiagram
    class HomeTheater {
        +StartMovie(string title)
        +EndMovie()
    }
    class Projector {
        +TurnOn()
        +SelectInput(string input)
        +TurnOff()
    }
    class SoundSystem {
        +TurnOn()
        +SetVolume(int volume)
        +TurnOff()
    }
    class MoviePlayer {
        +Play(string title)
        +Stop()
    }
    HomeTheater --> Projector
    HomeTheater --> SoundSystem
    HomeTheater --> MoviePlayer
```

## Pattern Participants

- [`HomeTheater`](HomeTheater.cs) owns the task-level sequencing.
- [`Projector`](Projector.cs) tracks power and input.
- [`SoundSystem`](SoundSystem.cs) tracks power and volume.
- [`MoviePlayer`](MoviePlayer.cs) tracks playback.
- [`FacadeExample`](FacadeExample.cs) creates and runs the scenario.

## Folder Structure

```text
Facade/
├── Projector.cs
├── SoundSystem.cs
├── MoviePlayer.cs
├── HomeTheater.cs
├── FacadeExample.cs
└── README.md
```

## Implementation

Assemble the subsystem once and make the common task the facade's public operation.

```csharp
var theater = new HomeTheater(projector, sound, player);
theater.StartMovie("Matinee");
theater.EndMovie();
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Facade
```

## Expected Output

```text
Scenario: Starting and stopping a home theater
Playing: The Design Patterns Show
Projector input: HDMI, sound volume: 25
Projector on: False, sound on: False, playing: none
```

## When to Use

Use a facade when many callers require a consistent, common operation across several objects.

## When Not to Use

Call a small subsystem directly if there is only one operation and the sequence stays local.

## Advantages

Clients depend on the task instead of device configuration and ordering.

## Disadvantages

A broad facade can grow into a large class if it takes responsibility for device-specific logic.

## Real-World Use Cases

Media playback, application startup routines, and recurring operations across a set of SDK components.

## Common Mistakes

Moving all device behavior into the facade leaves the subsystem unable to maintain its own invariants.

## Related Patterns

- [Adapter](../../Structural/Adapter/README.md) implements a client's existing contract by translating a mismatched interface.
- [Mediator](../../Behavioral/Mediator/README.md) coordinates continuing interactions among peers.

## Summary

Expose a task-level operation that delegates device work to the subsystem objects.
