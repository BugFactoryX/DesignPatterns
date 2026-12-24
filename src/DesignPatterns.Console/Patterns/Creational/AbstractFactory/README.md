# Abstract Factory

## Pattern Overview

A settings screen renders a matching button and checkbox for Windows or macOS.

**Category** [Creational](../README.md)

## Difficulty

🟡 **Intermediate**. Follow two product contracts through a shared factory.

## Prerequisites

Be comfortable programming to an interface. Read Factory Method first to see one product role before working with a family. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Creates related products through a family-specific factory.

## The Problem

If each screen selects each control independently, platform checks spread across the UI and one screen can mix incompatible styles.

## Real-World Analogy

A furniture showroom sells a matching desk and chair as one set. Choosing a different collection gives you a different pair. You can ask for a desk and a chair without having to decide their finishes individually.

## Without the Pattern

A small screen can choose both controls inline.

```csharp
IButton button = isWindows ? new WindowsButton() : new MacButton();
ICheckbox checkbox = isWindows ? new WindowsCheckbox() : new MacCheckbox();
```

## Why the Previous Solution Becomes a Problem

That direct choice works on one screen. Across several screens, every caller must apply the same platform rule. Changing the button branch without changing the checkbox branch can produce a mixed family.

## With the Pattern

A settings screen needs a button and a checkbox. The factory represents a platform family, and the two product interfaces let the screen render the controls the factory returns.

```csharp
var screen = new SettingsScreen(new MacUiFactory());
var controls = screen.Render();
```

[Full runnable example](AbstractFactoryExample.cs)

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
        +Render() IReadOnlyList~string~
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

The runnable example connects the roles for this scenario. The file table covers every participating source file.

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

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IButton.cs`](IButton.cs) | Product contract | Exposes `Render()` for a button. | Lets the screen render any platform's button. |
| [`ICheckbox.cs`](ICheckbox.cs) | Product contract | Exposes `Render()` for a checkbox. | Keeps checkbox rendering separate from button rendering. |
| [`IUiFactory.cs`](IUiFactory.cs) | Abstract factory | Declares `CreateButton()` and `CreateCheckbox()`. | Gives callers one dependency for a complete family. |
| [`WindowsUiFactory.cs`](WindowsUiFactory.cs) | Concrete factory | Creates a `WindowsButton` and a `WindowsCheckbox`. | Keeps Windows product choices together. |
| [`WindowsButton.cs`](WindowsButton.cs) | Concrete product | Returns the Windows button label. | Provides one implementation of the button contract. |
| [`WindowsCheckbox.cs`](WindowsCheckbox.cs) | Concrete product | Returns the Windows checkbox label. | Completes the Windows control family. |
| [`MacUiFactory.cs`](MacUiFactory.cs) | Concrete factory | Creates a `MacButton` and a `MacCheckbox`. | Keeps macOS product choices together. |
| [`MacButton.cs`](MacButton.cs) | Concrete product | Returns the macOS button label. | Provides the macOS implementation of the button contract. |
| [`MacCheckbox.cs`](MacCheckbox.cs) | Concrete product | Returns the macOS checkbox label. | Completes the macOS control family. |
| [`SettingsScreen.cs`](SettingsScreen.cs) | Client | Asks the factory for both products and renders them. | Shows that screen code can stay the same as the family changes. |
| [`AbstractFactoryExample.cs`](AbstractFactoryExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IButton.cs`](IButton.cs) and [`ICheckbox.cs`](ICheckbox.cs), then read the remaining roles in table order. Read [`AbstractFactoryExample.cs`](AbstractFactoryExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run "Abstract Factory"
```

1. The runner constructs a `SettingsScreen` with `WindowsUiFactory` and a separate screen with `MacUiFactory`.
2. `SettingsScreen.Render()` asks its injected factory for `CreateButton()` and `CreateCheckbox()`. Each factory returns both controls from its own family.
3. The screen calls `Render()` on the two product interfaces. The runner joins the returned labels, so the two matching families are visible in the output.

## Expected Output

```text
Scenario: Cross-platform settings screen
Windows button | Windows checkbox
macOS button | macOS checkbox
```

## Unit Tests Explained

[Open AbstractFactoryTests.cs](../../../../../tests/DesignPatterns.Tests/Creational/AbstractFactoryTests.cs) to see what the example guarantees.

- `WindowsFactoryCreatesAConsistentWindowsFamily` checks the concrete Windows button and checkbox together.
- `OneScreenCanRenderDifferentFamilies` checks that the same screen class can render Windows and macOS controls using only its supplied factory.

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

## Common Beginner Mistakes

Mixing factories within one screen defeats the family compatibility guarantee.

## Practical Exercise

Sketch a third UI family with a button and a checkbox. List the three types you would add, then predict the string pair the existing `SettingsScreen` would render for that factory.

## Related Patterns

- [Factory Method](../../Creational/FactoryMethod/README.md) lets a creator subclass choose a product for its workflow.
- [Builder](../../Creational/Builder/README.md) assembles a single configurable product in steps.

## Summary

Make the family choice once and pass it to the code that uses the products.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Creational](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Factory Method](../FactoryMethod/README.md) | [Singleton](../Singleton/README.md) |
