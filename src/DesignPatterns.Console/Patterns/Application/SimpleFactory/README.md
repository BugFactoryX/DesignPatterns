# Simple Factory

## Pattern Overview

A checkout can print the same receipt in a readable layout or a compact one. One factory chooses the formatter and the caller uses its shared contract.

**Category** [Application & Data](../README.md)

## Difficulty

🟢 **Beginner**. Follow one selection from a format to an object.

## Prerequisites

Know how constructors create objects, how an interface defines a shared contract, and how an enum and a switch expression select an implementation. Read Factory Method first if you want to compare a subclass's creation method with this lesson's single factory. [Factory Method](../../Creational/FactoryMethod/README.md) · [Interfaces and polymorphism](../../../../../docs/LEARNING_GUIDE.md#interfaces-and-polymorphism)

## Intent

Centralize the choice of which formatter to construct.

## The Problem

A receipt appears on an order screen, in a downloaded file, and in a list of recent orders. Each caller needs a format, and the available formats can change.

## Real-World Analogy

A print dialog lets you choose a layout. The application hands the receipt to the chosen layout without assembling it itself.

## Without the Pattern

Start with a conditional in the checkout that chooses the text layout. That works for one screen. Multiple callers would have to repeat the same choices and remember to handle new formats.

## With the Pattern

ReceiptFormatterFactory receives the typed ReceiptFormat and creates the matching IReceiptFormatter. The caller calls Format on the result. Factory Method puts the choice in a creator subclass that participates in a shared workflow. This example keeps the choice in one factory method on a static type.

```csharp
var formatter = ReceiptFormatterFactory.Create(ReceiptFormat.Compact);
var receipt = formatter.Format("A-100", 42.50m);
```

## UML Class Diagram

```mermaid
classDiagram
    class IReceiptFormatter
    <<interface>> IReceiptFormatter
    IReceiptFormatter <|.. PlainTextReceiptFormatter
    IReceiptFormatter <|.. CompactReceiptFormatter
    ReceiptFormatterFactory ..> ReceiptFormat : selects
    ReceiptFormatterFactory ..> IReceiptFormatter : creates
    SimpleFactoryExample ..> ReceiptFormatterFactory : calls
```

## File-by-File Explanation

| File | Responsibility |
| --- | --- |
| [SimpleFactoryExample.cs](SimpleFactoryExample.cs) | Runs both formats with the same order number and total. |
| [ReceiptFormat.cs](ReceiptFormat.cs) | Names the formats a caller can request. |
| [ReceiptFormatterFactory.cs](ReceiptFormatterFactory.cs) | Keeps construction and validation of format choices in one place. |
| [IReceiptFormatter.cs](IReceiptFormatter.cs) | Gives callers a stable Format operation. |
| [PlainTextReceiptFormatter.cs](PlainTextReceiptFormatter.cs) | Creates the readable receipt layout. |
| [CompactReceiptFormatter.cs](CompactReceiptFormatter.cs) | Creates the shorter receipt layout. |

## Step-by-Step Execution

Start with [SimpleFactoryExample.cs](SimpleFactoryExample.cs). Start at the runner and follow one format into the factory switch. The formatter produces the receipt, then the runner repeats the call with the same data and the other format.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run "Simple Factory"
```

## Expected Output

```text
Scenario: Receipt formatting
Order A-100, total 42.50 EUR
[A-100] 42.50 EUR
```

## Unit Tests Explained

The format cases assert the actual receipt text. An unknown enum value must be rejected before the caller receives a formatter. [SimpleFactoryTests.cs](../../../../../tests/DesignPatterns.Tests/Application/SimpleFactoryTests.cs)

## When to Use

Use a factory when more than one caller needs the same construction choices.

## When Not to Use

Construct the type at the call site when one type meets a single caller's needs.

## Practical Exercise

Add an itemized format and a test. Count how many places need to know about the new formatter.

## Related Patterns

[Factory Method](../../Creational/FactoryMethod/README.md) shows a creator subclass supplying one step of a shared workflow.

[Back to Application & Data](../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Learning guide](../../../../../docs/LEARNING_GUIDE.md)
