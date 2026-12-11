# Abstract Factory

## Overview

A settings screen renders a matching button and checkbox for Windows or macOS.

## Category

[Creational](../README.md)

## Difficulty

**Intermediate**. Follow two product contracts through a shared factory.

## Intent

Creates related products through a family-specific factory.

## Problem

If each screen selects each control independently, platform checks spread across the UI and one screen can mix incompatible styles.

## Without the Pattern

A small screen can choose both controls inline. Repeating these choices across screens makes it easy to update one branch and miss another.

```csharp
IButton button = isWindows ? new WindowsButton() : new MacButton();
ICheckbox checkbox = isWindows ? new WindowsCheckbox() : new MacCheckbox();
```

## Solution

Choose an IUiFactory at composition time. SettingsScreen requests both product roles from that factory and renders them through their interfaces.

## UML Class Diagram

```mermaid
classDiagram
    class IUiFactory {
        <<interface>>
        +CreateButton() IButton
        +CreateCheckbox() ICheckbox
    }
    class IButton {
        <<interface>>
        +Render() string
    }
    class ICheckbox {
        <<interface>>
        +Render() string
    }
    class SettingsScreen {
        +Render()
    }
    IUiFactory <|.. WindowsUiFactory
    IUiFactory <|.. MacUiFactory
    IButton <|.. WindowsButton
    IButton <|.. MacButton
    ICheckbox <|.. WindowsCheckbox
    ICheckbox <|.. MacCheckbox
    SettingsScreen --> IUiFactory
    WindowsUiFactory ..> WindowsButton
    WindowsUiFactory ..> WindowsCheckbox
    MacUiFactory ..> MacButton
    MacUiFactory ..> MacCheckbox
```

## Pattern Participants

- [`IUiFactory`](IUiFactory.cs) defines the two roles in a family.
- [`IButton`](IButton.cs) defines how a button renders.
- [`ICheckbox`](ICheckbox.cs) defines how a checkbox renders.
- [`WindowsUiFactory`](WindowsUiFactory.cs) creates the Windows controls.
- [`MacUiFactory`](MacUiFactory.cs) creates the macOS controls.
- [`SettingsScreen`](SettingsScreen.cs) consumes the family through its contracts.
- [`AbstractFactoryExample`](AbstractFactoryExample.cs) creates and runs the scenario.

## Folder Structure

```text
AbstractFactory/
├── IUiFactory.cs
├── IButton.cs
├── ICheckbox.cs
├── WindowsUiFactory.cs
├── MacUiFactory.cs
├── WindowsButton.cs
├── WindowsCheckbox.cs
├── MacButton.cs
├── MacCheckbox.cs
├── SettingsScreen.cs
├── AbstractFactoryExample.cs
└── README.md
```

## Implementation

Supply a factory when composing the screen. The same Render call works for either platform.

```csharp
var screen = new SettingsScreen(new MacUiFactory());
var controls = screen.Render();
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run "Abstract Factory"
```

## Expected Output

```text
Scenario: Cross-platform settings screen
Windows button | Windows checkbox
macOS button | macOS checkbox
```

## When to Use

Choose this pattern when several product roles must stay compatible as a group.

## When Not to Use

Construct the controls directly when the application supports one small, fixed family.

## Advantages

A new platform family can arrive without screen changes.

## Disadvantages

Adding a product role requires a change to the factory interface and all concrete factories.

## Real-World Use Cases

Themed controls, storage drivers with matching connection and transaction objects, and platform-specific toolkits.

## Common Mistakes

Mixing factories within one screen defeats the family compatibility guarantee.

## Related Patterns

- [Factory Method](../../Creational/FactoryMethod/README.md) lets a creator subclass choose a product for its workflow.
- [Builder](../../Creational/Builder/README.md) assembles a single configurable product in steps.

## Summary

Make the family choice once and pass it to the code that uses the products.
