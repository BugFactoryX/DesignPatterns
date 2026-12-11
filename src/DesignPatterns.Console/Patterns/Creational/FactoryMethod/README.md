# Factory Method

## Overview

The same send operation delivers a local demonstration message through email or SMS.

## Category

[Creational](../README.md)

## Difficulty

**Intermediate**. Trace an inherited operation to its overridden creation method.

## Intent

Lets creator subclasses choose the product used by a shared workflow.

## Problem

A notification workflow needs consistent validation while the concrete transport varies by sender.

## Without the Pattern

A conditional handles two fixed transports. Each new transport requires an edit to the send workflow or to a separate centralized selection function.

```csharp
ArgumentException.ThrowIfNullOrWhiteSpace(message);
INotification notification = bySms ? new SmsNotification() : new EmailNotification();
return notification.Deliver(message);
```

## Solution

NotificationSender performs common validation and calls CreateNotification. Each concrete creator overrides this method to supply its product.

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
- [`INotification`](INotification.cs) defines delivery for the common workflow.
- [`FactoryMethodExample`](FactoryMethodExample.cs) creates and runs the scenario.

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

## Implementation

Call Send through the base creator type. The override selects the notification at the point where it is needed.

```csharp
NotificationSender sender = new SmsSender();
var delivery = sender.Send("Your order is ready.");
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run "Factory Method"
```

## Expected Output

```text
Scenario: Notification delivery
Email delivered: Your order is ready.
SMS delivered: Your order is ready.
```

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

## Common Mistakes

Calling a static switch-based creation method a GoF Factory Method obscures the role of the creator hierarchy. The overridable creation hook is the variation point.

## Related Patterns

- [Abstract Factory](../../Creational/AbstractFactory/README.md) passes a factory object for a set of related products.
- [Template Method](../../Behavioral/TemplateMethod/README.md) uses inheritance to vary individual steps in a fixed workflow.

## Summary

Keep the workflow in the base creator and put the product choice in an override.
