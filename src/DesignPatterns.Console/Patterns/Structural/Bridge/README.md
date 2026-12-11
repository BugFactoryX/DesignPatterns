# Bridge

## Overview

A basic remote controls a television. An advanced remote uses the same device contract to mute a radio.

## Category

[Structural](../README.md)

## Difficulty

**Intermediate**. Follow the abstraction and implementation sides of the bridge.

## Intent

Lets remote controls and devices vary independently through a shared device contract.

## Problem

Device types and remote features grow independently. Device-specific remote subclasses would multiply with each new combination.

## Without the Pattern

A television-specific class can delegate directly to its television. A radio remote and advanced remotes would need their own implementations.

```csharp
public sealed class TelevisionRemote(Television television)
{
    public void VolumeUp() => television.SetVolume(television.Volume + 10);
}
```

## Solution

RemoteControl defines operations for callers and delegates device operations to IDevice. AdvancedRemoteControl adds mute through the same bridge. The device types implement the device contract independently.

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
- [`IDevice`](IDevice.cs) defines the configurable implementation side and its shared volume bounds.
- [`Television`](Television.cs) implements television power and volume.
- [`Radio`](Radio.cs) implements radio power and volume.
- [`BridgeExample`](BridgeExample.cs) creates and runs the scenario.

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

## Implementation

Compose a remote with any device that implements the contract. The combination is decided at construction.

```csharp
var radio = new Radio();
var remote = new AdvancedRemoteControl(radio);
remote.TogglePower();
remote.Mute();
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Bridge
```

## Expected Output

```text
Scenario: Remote controls for a television and a radio
Television powered on: True, volume: 40
Radio powered on: True, volume: 0
```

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

## Common Mistakes

Type-checking concrete devices in the remote ties the two hierarchies together again.

## Related Patterns

- [Adapter](../../Structural/Adapter/README.md) integrates with an existing incompatible interface.
- [Strategy](../../Behavioral/Strategy/README.md) changes an algorithm inside a context.

## Summary

Use composition across variation points that need to grow separately.
