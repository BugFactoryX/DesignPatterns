# Adapter

## Overview

A checkout client pays in euros through a provider that accepts integer cents.

## Category

[Structural](../README.md)

## Difficulty

**Beginner**. Follow a unit conversion across two interfaces.

## Intent

Translates a payment contract into the interface of a legacy provider.

## Problem

The provider's operation and amount units differ from the interface the checkout already uses.

## Without the Pattern

A checkout screen can perform the conversion itself. Every other caller then has to learn the same conversion and validation rules.

```csharp
decimal amountInEuros = 12.50m;
var receipt = provider.ChargeInCents(decimal.ToInt32(amountInEuros * 100));
```

## Solution

PaymentAdapter implements the checkout contract. It validates the amount, converts it to whole cents, and forwards the charge to the legacy object.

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
- [`AdapterExample`](AdapterExample.cs) creates and runs the scenario.

## Folder Structure

```text
Adapter/
├── IPaymentProcessor.cs
├── LegacyPaymentProvider.cs
├── PaymentAdapter.cs
├── AdapterExample.cs
└── README.md
```

## Implementation

Use the adapter anywhere that takes an IPaymentProcessor.

```csharp
IPaymentProcessor payments = new PaymentAdapter(provider);
var receipt = payments.Pay(12.50m);
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Adapter
```

## Expected Output

```text
Scenario: Legacy payment provider integration
Legacy provider charged 1250 cents.
Total charged: 1250 cents.
```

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

## Common Mistakes

Truncating fractional cents silently can charge a different amount from the one the caller requested.

## Related Patterns

- [Facade](../../Structural/Facade/README.md) introduces a convenient workflow over a subsystem.
- [Bridge](../../Structural/Bridge/README.md) separates planned dimensions of variation.

## Summary

Keep the client's contract stable by translating at the boundary.
