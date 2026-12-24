# Bridge

## Pattern Overview

A basic remote controls a television. An advanced remote uses the same device contract to mute a radio.

**Category** [Structural](../README.md)

## Difficulty

🟡 **Intermediate**. Follow the abstraction and implementation sides of the bridge.

## Prerequisites

Know how a class holds another object and calls it through an interface. Basic inheritance helps with the advanced remote. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#composition-and-encapsulation).

## Intent

Lets remote controls and devices vary independently through a shared device contract.

## The Problem

Device types and remote features grow independently. Device-specific remote subclasses would multiply with each new combination.

## Real-World Analogy

A universal remote puts buttons on one side and support for different devices on the other. You can add a mute button or add support for a new receiver without building a separate remote model for every combination.

## Without the Pattern

A caller can configure one television directly.

```csharp
var television = new Television();
television.TurnOn();
television.SetVolume(television.Volume + 10);
```

## Why the Previous Solution Becomes a Problem

A television-specific remote is reasonable by itself. With basic and advanced controls across multiple device types, one class per pairing repeats common operations and makes each dimension harder to change.

## With the Pattern

`RemoteControl` holds an `IDevice`. The device side owns power and volume details, while `AdvancedRemoteControl` extends the control side with mute.

```csharp
var radio = new Radio();
var remote = new AdvancedRemoteControl(radio);
remote.TogglePower();
remote.Mute();
```

[Full runnable example](BridgeExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class RemoteControl {
        +TogglePower()
        +VolumeUp()
    }
    class AdvancedRemoteControl {
        +Mute()
    }
    class IDevice {
        <<interface>>
        +int MinimumVolume$
        +int MaximumVolume$
        +TurnOn()
        +TurnOff()
        +SetVolume(int volume)
    }
    RemoteControl <|-- AdvancedRemoteControl
    RemoteControl --> IDevice : bridge
    IDevice <|.. Television
    IDevice <|.. Radio
```

## Pattern Participants

- [`RemoteControl`](RemoteControl.cs) defines the basic control abstraction.
- [`AdvancedRemoteControl`](AdvancedRemoteControl.cs) adds mute without knowing the device type.
- [`IDevice`](IDevice.cs) defines the implementation contract. Its internal `ClampVolume` operation applies the same bounds to both devices.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Bridge/
├── IDevice.cs
├── Television.cs
├── Radio.cs
├── RemoteControl.cs
├── AdvancedRemoteControl.cs
├── BridgeExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IDevice.cs`](IDevice.cs) | Implementation contract | Exposes power and volume operations and owns the shared volume limits. | Connects either remote to a supported device. |
| [`Television.cs`](Television.cs) | Concrete implementation | Tracks television power and clamps its volume. | Supplies one device that works with the same control contract. |
| [`Radio.cs`](Radio.cs) | Concrete implementation | Tracks radio power and starts with its own default volume. | Shows that devices can have distinct behavior within the same contract. |
| [`RemoteControl.cs`](RemoteControl.cs) | Abstraction | Uses the stored `IDevice` for power and volume controls. | Keeps control operations independent of the chosen device. |
| [`AdvancedRemoteControl.cs`](AdvancedRemoteControl.cs) | Refined abstraction | Adds `Mute()` to the inherited controls. | Extends the remote side without adding device-specific variants. |
| [`BridgeExample.cs`](BridgeExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IDevice.cs`](IDevice.cs) and [`Television.cs`](Television.cs), then read the remaining roles in table order. Read [`BridgeExample.cs`](BridgeExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Bridge
```

1. The runner pairs a `RemoteControl` with `Television`, then toggles power and increases its volume.
2. It pairs an `AdvancedRemoteControl` with `Radio`, turns it on, and calls `Mute()`. Mute sets the device volume to the minimum defined by `IDevice`.
3. Both remotes perform their operations through `IDevice`. The runner reads the resulting power and volume values from the actual devices.

## Expected Output

```text
Scenario: Remote controls for a television and a radio
Television powered on: True, volume: 40
Radio powered on: True, volume: 0
```

## Unit Tests Explained

The boundary tests set both devices below the minimum and above the maximum and check the resulting volume.

[Open BridgeTests.cs](../../../../../tests/DesignPatterns.Tests/Structural/BridgeTests.cs) to see what the example guarantees.

- `BasicRemoteTogglesPowerAndIncreasesVolumeThroughTheDeviceContract` checks the common remote operations.
- `AdvancedRemoteCanMuteEitherDevice` checks that the same advanced operation works with both supported devices.

## When to Use

Use Bridge when two parts of an abstraction must evolve independently.

## When Not to Use

Keep one concrete controller if the product has one type of device and one set of controls.

## Advantages

A new device works with both remote variants through one small contract.

## Disadvantages

The extra interface adds design work, especially when devices have very different capabilities.

## Real-World Use Cases

Shape APIs over multiple renderers, data access APIs over different backends, and remote controls over devices.

## Common Beginner Mistakes

Type-checking concrete devices in the remote ties the two hierarchies together again.

## Practical Exercise

Pair `AdvancedRemoteControl` with a `Television` using the existing constructors. Predict the volume when you increase it once and then mute. Identify the side you would change to support a new kind of device.

## Related Patterns

- [Adapter](../../Structural/Adapter/README.md) integrates with an existing incompatible interface.
- [Strategy](../../Behavioral/Strategy/README.md) changes an algorithm inside a context.

## Summary

Use composition across variation points that need to grow separately.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Structural](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Composite](../Composite/README.md) | [Flyweight](../Flyweight/README.md) |
