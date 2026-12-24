# Strategy

## Pattern Overview

One payment context processes the same amount using three simulated payment methods with different fees.

**Category** [Behavioral](../README.md)

## Difficulty

🟢 **Beginner**. Swap the object that performs a payment while keeping the caller unchanged.

## Prerequisites

Know how a class can call different implementations through one interface. The example uses simulated payments and `decimal` amounts. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism).

## Intent

Switches how payment fees are calculated while keeping checkout the same.

## The Problem

A checkout needs interchangeable payment policies without spreading an algorithm selection switch across its callers.

## Real-World Analogy

At checkout, a shopper chooses a card, PayPal, or bank transfer. The checkout still asks for one payment, even though each method calculates its fee differently.

## Without the Pattern

A conditional can compute fees for a small fixed set of payment methods.

```csharp
decimal fee = method switch
{
    "Credit Card" => amount * 0.02m,
    "PayPal" => amount * 0.03m + 0.30m,
    "Bank Transfer" => 1m,
    _ => throw new ArgumentException("Unknown payment method.")
};
```

## Why the Previous Solution Becomes a Problem

A switch can work for a checkout with one or two fee formulas. Adding or changing a method edits the same checkout code each time, so testing a fee change also means navigating unrelated methods.

## With the Pattern

`PaymentContext` validates the amount and delegates to its current `IPaymentStrategy`. Calling `SetStrategy()` changes the next algorithm while the `Pay()` entry point remains the same. A strategy is required at construction and during replacement. A rejected replacement preserves the existing strategy.

```csharp
var context = new PaymentContext(new CreditCardPayment());
var card = context.Pay(100m);
context.SetStrategy(new BankTransferPayment());
var transfer = context.Pay(100m);
```

[Full runnable example](StrategyExample.cs)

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

The runnable example connects the roles for this scenario. The file table covers every participating source file.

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

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IPaymentStrategy.cs`](IPaymentStrategy.cs) | Strategy contract | Declares `Pay()` and its receipt result. | Lets several algorithms fit the same entry point. |
| [`PaymentReceipt.cs`](PaymentReceipt.cs) | Result | Stores the method, amount, fee, and computed total. | Gives the caller one result shape for all payment methods. |
| [`CreditCardPayment.cs`](CreditCardPayment.cs) | Concrete strategy | Calculates and rounds a two-percent fee. | Contains the card-specific policy. |
| [`PayPalPayment.cs`](PayPalPayment.cs) | Concrete strategy | Calculates and rounds three percent plus a fixed fee. | Keeps this distinct fee formula separate. |
| [`BankTransferPayment.cs`](BankTransferPayment.cs) | Concrete strategy | Uses a flat fee for a bank transfer. | Provides another algorithm with the same contract. |
| [`PaymentContext.cs`](PaymentContext.cs) | Context | Validates the amount and uses the selected strategy. | Keeps the shared payment operation separate from fee calculations. |
| [`StrategyExample.cs`](StrategyExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IPaymentStrategy.cs`](IPaymentStrategy.cs) and [`PaymentReceipt.cs`](PaymentReceipt.cs), then read the remaining roles in table order. Read [`StrategyExample.cs`](StrategyExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Strategy
```

1. The runner creates one `PaymentContext` with `CreditCardPayment` and pays €100. The strategy returns a receipt with its calculated fee and total.
2. The runner calls `SetStrategy(new PayPalPayment())` and repeats the same payment. Only the implementation used by the context changes.
3. It repeats the action with `BankTransferPayment` and prints each receipt. The three charges show how the chosen fee policy affects the result.

The entry point stays the same when the runner switches from card to PayPal.

```mermaid
sequenceDiagram
    participant Example as StrategyExample
    participant Context as PaymentContext
    participant Card as CreditCardPayment
    participant PayPal as PayPalPayment
    Example->>Context: Pay(100m)
    Context->>Card: Pay(100m)
    Card-->>Context: PaymentReceipt
    Context-->>Example: PaymentReceipt
    Example->>Context: SetStrategy(payPal)
    Example->>Context: Pay(100m)
    Context->>PayPal: Pay(100m)
    PayPal-->>Context: PaymentReceipt
    Context-->>Example: PaymentReceipt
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

## Unit Tests Explained

[Open StrategyTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/StrategyTests.cs) to see what the example guarantees.

- `RuntimeSwitchingChangesThePaymentAlgorithm` checks that one context can switch policy and return different charges.
- `ContextRejectsNonPositivePayments` checks that shared validation applies independently of the current strategy.
- `ContextRequiresAnInitialStrategy` and `RejectedStrategyReplacementPreservesTheCurrentPaymentPolicy` verify the required strategy and preservation of the current algorithm after invalid input.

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

## Common Beginner Mistakes

Putting a method switch back inside PaymentContext removes the flexibility offered by interchangeable strategy objects.

## Practical Exercise

Design an additional simulated strategy with a €0.50 flat fee. Predict its receipt for €100, and identify which interface it would implement and which call would select it.

## Related Patterns

- [State](../../Behavioral/State/README.md) uses states to govern permissible lifecycle transitions.
- [Template Method](../../Behavioral/TemplateMethod/README.md) varies inherited steps within a fixed workflow.
- [Command](../../Behavioral/Command/README.md) wraps a particular request for execution or undo.

## Summary

Pass in the object that performs the algorithm and swap it when the policy changes.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Adapter](../../Structural/Adapter/README.md) | [Decorator](../../Structural/Decorator/README.md) |
