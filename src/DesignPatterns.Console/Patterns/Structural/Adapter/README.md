# Adapter

## Pattern Overview

A checkout client pays in euros through a provider that accepts integer cents.

**Category** [Structural](../README.md)

## Difficulty

🟢 **Beginner**. Follow a unit conversion across two interfaces.

## Prerequisites

Know how to call a method through an interface. The example also uses `decimal` to represent amounts. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Translates a payment contract into the interface of a legacy provider.

## The Problem

The provider's operation and amount units differ from the interface the checkout already uses.

## Real-World Analogy

A travel plug adapter lets a familiar charger connect to a different outlet. The charger and the outlet keep their existing shapes. The adapter handles the mismatch between them.

## Without the Pattern

A checkout screen can perform the conversion itself.

```csharp
decimal amountInEuros = 12.50m;
var receipt = provider.ChargeInCents(decimal.ToInt32(amountInEuros * 100));
```

## Why the Previous Solution Becomes a Problem

A single caller can convert euros to cents and call the old provider directly. Once several callers need that service, they can disagree about rounding or accidentally submit a fractional cent. Keeping the conversion together also keeps provider-specific details away from checkout code.

## With the Pattern

`PaymentAdapter` implements the caller's `IPaymentProcessor` interface. It checks the amount, translates euros into whole cents, and forwards the charge to the existing provider.

```csharp
var provider = new LegacyPaymentProvider();
IPaymentProcessor payments = new PaymentAdapter(provider);
var receipt = payments.Pay(12.50m);
```

[Full runnable example](AdapterExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class IPaymentProcessor {
        <<interface>>
        +Pay(decimal amount) string
    }
    class PaymentAdapter {
        +Pay(decimal amount) string
    }
    class LegacyPaymentProvider {
        +ChargeInCents(int cents) string
        +int TotalChargedInCents
    }
    IPaymentProcessor <|.. PaymentAdapter
    PaymentAdapter --> LegacyPaymentProvider : delegates
```

## Pattern Participants

- [`IPaymentProcessor`](IPaymentProcessor.cs) is the target interface the checkout expects.
- [`PaymentAdapter`](PaymentAdapter.cs) owns translation and amount validation.
- [`LegacyPaymentProvider`](LegacyPaymentProvider.cs) accepts cents and records charged totals locally.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Adapter/
├── IPaymentProcessor.cs
├── LegacyPaymentProvider.cs
├── PaymentAdapter.cs
├── AdapterExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IPaymentProcessor.cs`](IPaymentProcessor.cs) | Target contract | Exposes `Pay(decimal)` in euros. | Represents the interface checkout code expects. |
| [`LegacyPaymentProvider.cs`](LegacyPaymentProvider.cs) | Adaptee | Accepts whole cents through `ChargeInCents()` and records its total. | Represents an existing API with a different unit. |
| [`PaymentAdapter.cs`](PaymentAdapter.cs) | Adapter | Validates euros, converts them to cents, and delegates to the provider. | Keeps the conversion and compatibility decisions in one place. |
| [`AdapterExample.cs`](AdapterExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IPaymentProcessor.cs`](IPaymentProcessor.cs) and [`LegacyPaymentProvider.cs`](LegacyPaymentProvider.cs), then read the remaining roles in table order. Read [`AdapterExample.cs`](AdapterExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Adapter
```

1. The runner creates `LegacyPaymentProvider` and wraps it in `PaymentAdapter`, exposed through `IPaymentProcessor`.
2. The caller uses `Pay(12.50m)`. The adapter requires a positive amount representable in whole cents and calls `ChargeInCents(1250)`.
3. The provider records its updated total and returns a confirmation. The runner prints both lines.

The charge crosses the adapter boundary once.

```mermaid
sequenceDiagram
    participant Example as AdapterExample
    participant Adapter as PaymentAdapter
    participant Provider as LegacyPaymentProvider
    Example->>Adapter: Pay(12.50m)
    Adapter->>Provider: ChargeInCents(1250)
    Provider-->>Adapter: Confirmation
    Adapter-->>Example: Confirmation
```

## Expected Output

```text
Scenario: Legacy payment provider integration
Legacy provider charged 1250 cents.
Total charged: 1250 cents.
```

## Unit Tests Explained

[Open AdapterTests.cs](../../../../../tests/DesignPatterns.Tests/Structural/AdapterTests.cs) to see what the example guarantees.

- `PayTranslatesEurosIntoWholeCentsAndDelegates` checks both the returned message and the recorded number of cents.
- `SubCentAmountsAreRejectedBeforeTheProviderIsCalled` checks that invalid precision leaves the provider's recorded total untouched.

## When to Use

Use an adapter when a client contract already exists and an otherwise useful dependency has a mismatched interface.

## When Not to Use

Change one internal interface if you own both sides and can migrate all callers together.

## Advantages

Translation and validation live at the integration boundary.

## Disadvantages

Every contract mismatch needs a deliberate mapping, including limits and failure behavior.

## Real-World Use Cases

Legacy payment interfaces, third-party SDK wrappers, and data format translation.

## Common Beginner Mistakes

Truncating fractional cents silently can charge a different amount from the one the caller requested.

## Practical Exercise

Predict what happens for `Pay(8.35m)` and `Pay(8.355m)`. Explain which result the provider would record and where the second input would be rejected.

## Related Patterns

- [Facade](../../Structural/Facade/README.md) introduces a convenient workflow over a subsystem.
- [Bridge](../../Structural/Bridge/README.md) separates planned dimensions of variation.

## Summary

Keep the client's contract stable by translating at the boundary.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Structural](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Facade](../Facade/README.md) | [Strategy](../../Behavioral/Strategy/README.md) |
