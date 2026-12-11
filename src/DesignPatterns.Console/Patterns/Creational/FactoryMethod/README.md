# Factory Method

## Pattern Overview

The same send operation delivers a local demonstration message through email or SMS.

**Category** [Creational](../README.md)

## Difficulty

🟡 **Intermediate**. Trace an inherited operation to its overridden creation method.

## Prerequisites

Know how a derived class overrides an abstract method while inheriting a public workflow. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#abstract-classes-and-inheritance).

## Intent

Lets creator subclasses choose the product used by a shared workflow.

## The Problem

A notification workflow needs consistent validation while the concrete transport varies by sender.

## Real-World Analogy

A print shop accepts and checks an order the same way for flyers and posters. The workstation finishing the order chooses the appropriate printing equipment, while the front desk follows the same steps.

## Without the Pattern

A conditional handles two fixed transports.

```csharp
ArgumentException.ThrowIfNullOrWhiteSpace(message);
INotification notification = bySms ? new SmsNotification() : new EmailNotification();
return notification.Deliver(message);
```

## Why the Previous Solution Becomes a Problem

A central conditional works for two transports. Once several transports are added, introducing one requires editing the common send path. Its validation and delivery logic then change alongside unrelated transport choices.

## With the Pattern

`NotificationSender.Send()` defines the shared send workflow. Its protected factory method lets each concrete sender decide which `INotification` object that workflow will use.

```csharp
NotificationSender sender = new SmsSender();
var delivery = sender.Send("Your order is ready.");
```

[Full runnable example](FactoryMethodExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class NotificationSender {
        <<abstract>>
        +Send(string message) string
        #CreateNotification() INotification
    }
    class INotification {
        <<interface>>
        +Deliver(string message) string
    }
    NotificationSender <|-- EmailSender
    NotificationSender <|-- SmsSender
    INotification <|.. EmailNotification
    INotification <|.. SmsNotification
    NotificationSender ..> INotification : uses
    EmailSender ..> EmailNotification : creates
    SmsSender ..> SmsNotification : creates
```

## Pattern Participants

- [`NotificationSender`](NotificationSender.cs) owns validation and invokes the factory method.
- [`EmailSender`](EmailSender.cs) creates an email product.
- [`SmsSender`](SmsSender.cs) creates an SMS product.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
FactoryMethod/
├── INotification.cs
├── EmailNotification.cs
├── SmsNotification.cs
├── NotificationSender.cs
├── EmailSender.cs
├── SmsSender.cs
├── FactoryMethodExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`INotification.cs`](INotification.cs) | Product contract | Declares `Deliver()` for a notification. | Lets `Send()` use any result of the factory method. |
| [`NotificationSender.cs`](NotificationSender.cs) | Creator | Validates the message, calls `CreateNotification()`, and delegates delivery. | Centralizes the part of sending that every transport shares. |
| [`EmailSender.cs`](EmailSender.cs) | Concrete creator | Returns an `EmailNotification` from its override. | Keeps the email product choice out of the workflow. |
| [`EmailNotification.cs`](EmailNotification.cs) | Concrete product | Returns the simulated email delivery message. | Implements the email-specific result. |
| [`SmsSender.cs`](SmsSender.cs) | Concrete creator | Returns an `SmsNotification` from its override. | Keeps the SMS product choice out of the workflow. |
| [`SmsNotification.cs`](SmsNotification.cs) | Concrete product | Returns the simulated SMS delivery message. | Implements the SMS-specific result. |
| [`FactoryMethodExample.cs`](FactoryMethodExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`INotification.cs`](INotification.cs) and [`NotificationSender.cs`](NotificationSender.cs), then read the remaining roles in table order. Read [`FactoryMethodExample.cs`](FactoryMethodExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run "Factory Method"
```

1. The runner puts an `EmailSender` and an `SmsSender` into a collection of `NotificationSender` references.
2. For each sender, `Send()` validates the message and calls the implementation of `CreateNotification()` selected by the concrete sender.
3. The returned product runs `Deliver()` and supplies the result string. The runner prints one email result and one SMS result.

## Expected Output

```text
Scenario: Notification delivery
Email delivered: Your order is ready.
SMS delivered: Your order is ready.
```

## Unit Tests Explained

[Open FactoryMethodTests.cs](../../../../../tests/DesignPatterns.Tests/Creational/FactoryMethodTests.cs) to see what the example guarantees.

- `EmailSenderChoosesEmailDelivery` and `SmsSenderChoosesSmsDelivery` check that each creator supplies the intended product through the common send method.
- `SharedWorkflowRejectsAnEmptyMessage` checks that validation applies before a product is used.

## When to Use

Use the pattern when subclasses already provide workflow variants and the variation is a product choice.

## When Not to Use

Use a constructor, delegate, or small switch when the client only needs centralized product selection.

## Advantages

New sender subclasses reuse validation and delivery sequencing.

## Disadvantages

Each variant introduces another creator type and inherits the base creator contract.

## Real-World Use Cases

Export jobs selecting a writer, transport-specific notifications, and framework hooks that create controls.

## Common Beginner Mistakes

Calling a static switch-based creation method a GoF Factory Method obscures the role of the creator hierarchy. The overridable creation hook is the variation point.

## Practical Exercise

Describe a console-only notification delivery and the sender that would create it. Identify which method you would override and which existing validation the new sender would inherit.

## Related Patterns

- [Abstract Factory](../../Creational/AbstractFactory/README.md) passes a factory object for a set of related products.
- [Template Method](../../Behavioral/TemplateMethod/README.md) uses inheritance to vary individual steps in a fixed workflow.

## Summary

Keep the workflow in the base creator and put the product choice in an override.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Creational](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Proxy](../../Structural/Proxy/README.md) | [Abstract Factory](../AbstractFactory/README.md) |
