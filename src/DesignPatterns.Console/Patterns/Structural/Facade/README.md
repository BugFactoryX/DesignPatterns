# Facade

## Pattern Overview

A caller starts a movie with one operation that configures the projector, sound, and playback.

**Category** [Structural](../README.md)

## Difficulty

🟢 **Beginner**. Follow the sequence the facade applies to three devices.

## Prerequisites

Know how one class can hold several other objects and call their public methods. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#classes-and-objects).

## Intent

Coordinates home theater devices through a small task-oriented interface.

## The Problem

Multiple callers must remember the same device ordering, configuration values, and shutdown sequence.

## Real-World Analogy

A universal 'Watch movie' button turns on the screen, selects an input, and prepares the sound. You can start the activity without remembering which device to operate first.

## Without the Pattern

A caller can configure every device itself.

```csharp
projector.TurnOn();
projector.SelectInput("HDMI");
sound.TurnOn();
sound.SetVolume(25);
player.Play("Matinee");
```

## Why the Previous Solution Becomes a Problem

Driving each device directly is useful for custom settings. When every normal viewing session repeats the same steps, callers can choose different orders or forget to stop one subsystem.

## With the Pattern

`HomeTheater` exposes operations for a full viewing session. It owns the startup and shutdown order while each device retains its own behavior.

```csharp
var theater = new HomeTheater(new Projector(), new SoundSystem(), new MoviePlayer());
theater.StartMovie("Matinee");
theater.EndMovie();
```

[Full runnable example](FacadeExample.cs)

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

The runnable example connects the roles for this scenario. The file table covers every participating source file.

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

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`Projector.cs`](Projector.cs) | Subsystem device | Owns its power state and selected input. | Keeps projector-specific rules with the projector. |
| [`SoundSystem.cs`](SoundSystem.cs) | Subsystem device | Owns power and volume, including volume bounds. | Keeps sound configuration independent of the movie workflow. |
| [`MoviePlayer.cs`](MoviePlayer.cs) | Subsystem device | Tracks which title is playing and can stop playback. | Handles playback separately from device setup. |
| [`HomeTheater.cs`](HomeTheater.cs) | Facade | Coordinates startup and shutdown across all three devices. | Gives clients one entry point for the common viewing task. |
| [`FacadeExample.cs`](FacadeExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`Projector.cs`](Projector.cs) and [`SoundSystem.cs`](SoundSystem.cs), then read the remaining roles in table order. Read [`FacadeExample.cs`](FacadeExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Facade
```

1. The runner constructs a projector, sound system, and movie player, then gives them to `HomeTheater`.
2. `StartMovie()` validates the title, powers on and configures the projector and sound, then starts the player. The runner reads back the observed state.
3. `EndMovie()` stops playback and turns off the two devices. The final printed line shows that the session ended.

## Expected Output

```text
Scenario: Starting and stopping a home theater
Playing: The Design Patterns Show
Projector input: HDMI, sound volume: 25
Projector on: False, sound on: False, playing: none
```

## Unit Tests Explained

[Open FacadeTests.cs](../../../../../tests/DesignPatterns.Tests/Structural/FacadeTests.cs) to see what the example guarantees.

- `StartMoviePreparesTheDevicesAndStartsPlayback` checks the device settings and the movie being played.
- `EndMovieStopsPlaybackAndTurnsOffBothDevices` checks the end of the session.
- `BadMovieTitleLeavesTheSubsystemsOff` checks that title validation happens before turning on devices.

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

## Common Beginner Mistakes

Moving all device behavior into the facade leaves the subsystem unable to maintain its own invariants.

## Practical Exercise

Write the device calls a caller would need for one movie session, then mark the ones already owned by `HomeTheater`. Explain which caller still benefits from accessing a subsystem directly.

## Related Patterns

- [Adapter](../../Structural/Adapter/README.md) implements a client's existing contract by translating a mismatched interface.
- [Mediator](../../Behavioral/Mediator/README.md) coordinates continuing interactions among peers.

## Summary

Expose a task-level operation that delegates device work to the subsystem objects.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Structural](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Prototype](../../Creational/Prototype/README.md) | [Adapter](../Adapter/README.md) |
