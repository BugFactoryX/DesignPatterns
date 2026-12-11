# Strategy

## Overview

One payment context processes the same amount using three simulated payment methods with different fees.

## Category

[Behavioral](../README.md)

## Difficulty

**Beginner**. Swap the object that performs a payment while keeping the caller unchanged.

## Intent

Selects interchangeable payment algorithms behind a common contract.

## Problem

A checkout needs interchangeable payment policies without spreading an algorithm selection switch across its callers.

## Without the Pattern

A conditional can compute fees for a small fixed set of payment methods. The checkout needs to be edited whenever a policy is added or changed.

```csharp
decimal fee = method switch
{
    "Credit Card" => amount * 0.02m,
    "PayPal" => amount * 0.03m + 0.30m,
    "Bank Transfer" => 1m,
    _ => throw new ArgumentException("Unknown payment method.")
};
```

## Solution

PaymentContext delegates an amount to the current IPaymentStrategy after validation. Each strategy computes a fee and returns a receipt. The caller can switch policies before the next payment.

## UML Class Diagram

```mermaid
classDiagram
    class IPaymentStrategy {
        <<interface>>
        +Pay(decimal amount) PaymentReceipt
    }
    class PaymentContext {
        +SetStrategy(IPaymentStrategy strategy)
        +Pay(decimal amount) PaymentReceipt
    }
    class PaymentReceipt {
        +decimal Amount
        +decimal Fee
        +decimal Total
    }
    PaymentContext --> IPaymentStrategy : delegates
    IPaymentStrategy <|.. CreditCardPayment
    IPaymentStrategy <|.. PayPalPayment
    IPaymentStrategy <|.. BankTransferPayment
    IPaymentStrategy ..> PaymentReceipt : returns
```

## Pattern Participants

- [`PaymentContext`](PaymentContext.cs) validates the shared input and delegates.
- [`IPaymentStrategy`](IPaymentStrategy.cs) defines the payment algorithm contract.
- [`CreditCardPayment`](CreditCardPayment.cs) calculates a two percent fee.
- [`PayPalPayment`](PayPalPayment.cs) calculates three percent plus a fixed fee.
- [`BankTransferPayment`](BankTransferPayment.cs) applies a flat fee.
- [`PaymentReceipt`](PaymentReceipt.cs) contains the simulated payment and computed total.
- [`StrategyExample`](StrategyExample.cs) creates and runs the scenario.

## Folder Structure

```text
Strategy/
├── IPaymentStrategy.cs
├── PaymentReceipt.cs
├── CreditCardPayment.cs
├── PayPalPayment.cs
├── BankTransferPayment.cs
├── PaymentContext.cs
├── StrategyExample.cs
└── README.md
```

## Implementation

Change the strategy between calls. Each returned receipt records the algorithm that produced it.

```csharp
var context = new PaymentContext(new CreditCardPayment());
var card = context.Pay(100m);
context.SetStrategy(new BankTransferPayment());
var transfer = context.Pay(100m);
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Strategy
```

## Expected Output

```text
Scenario: Payment processing
Payment strategy: Credit Card
Amount: 100.00 EUR
Fee: 2.00 EUR
Total charged (simulated): 102.00 EUR
Changing strategy...
Payment strategy: PayPal
Amount: 100.00 EUR
Fee: 3.30 EUR
Total charged (simulated): 103.30 EUR
Changing strategy...
Payment strategy: Bank Transfer
Amount: 100.00 EUR
Fee: 1.00 EUR
Total charged (simulated): 101.00 EUR
```

## When to Use

Use Strategy when a caller must swap algorithms that solve the same problem under one contract.

## When Not to Use

Use one function while there is one algorithm and no independent policy choice.

## Advantages

Payment policies can be tested independently and composed without changing the context.

## Disadvantages

Callers need a way to select the right policy and a common contract that fits every policy.

## Real-World Use Cases

Payment methods, sorting policies, shipping calculation, and file compression.

## Common Mistakes

Putting a method switch back inside PaymentContext removes the flexibility offered by interchangeable strategy objects.

## Related Patterns

- [State](../../Behavioral/State/README.md) uses states to govern permissible lifecycle transitions.
- [Template Method](../../Behavioral/TemplateMethod/README.md) varies inherited steps within a fixed workflow.
- [Command](../../Behavioral/Command/README.md) wraps a particular request for execution or undo.

## Summary

Pass in the object that performs the algorithm and swap it when the policy changes.
