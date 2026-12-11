# Interpreter

## Pattern Overview

Expression nodes evaluate the same numbers with two different groupings.

**Category** [Behavioral](../README.md)

## Difficulty

🔴 **Advanced**. Read a grammar and map recursive evaluation to its expression tree.

## Prerequisites

Know how nested objects can form a tree. Composite is a useful first example of asking all children to perform the same operation. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#composition-and-encapsulation).

## Intent

Evaluates arithmetic expressions by giving each syntax node its own rules.

## The Problem

A fixed formula cannot represent user-chosen operands and nesting. A small expression language needs a representation that can be evaluated repeatedly.

## Real-World Analogy

A recipe can call for a smaller sauce recipe as one ingredient. Each instruction can be understood separately, and the final result comes from following how those instructions are nested.

## Without the Pattern

Write a literal computation if the formula is fixed.

```csharp
var value = 2 + (3 * 4);
```

## Why the Previous Solution Becomes a Problem

A literal calculation is clear when the formula never changes. If formulas are assembled while the program runs, the grouping and operations need a representation that can be read independently of hard-coded C# expressions.

## With the Pattern

Every node implements `IExpression`. A number supplies a value, while sum and product nodes evaluate their children and combine the results. The tree structure encodes which operation is nested.

```csharp
IExpression expression = new SumExpression(
    new NumberExpression(2),
    new ProductExpression(new NumberExpression(3), new NumberExpression(4)));
var result = expression.Evaluate();
```

[Full runnable example](InterpreterExample.cs)

## UML Class Diagram

```mermaid
classDiagram
    class IExpression {
        <<interface>>
        +Evaluate() int
    }
    IExpression <|.. NumberExpression
    IExpression <|.. SumExpression
    IExpression <|.. ProductExpression
    SumExpression --> "2" IExpression : operands
    ProductExpression --> "2" IExpression : operands
```

## Pattern Participants

- [`IExpression`](IExpression.cs) defines how a syntax node evaluates.
- [`NumberExpression`](NumberExpression.cs) is the terminal literal.
- [`SumExpression`](SumExpression.cs) evaluates and adds its two operands.

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
Interpreter/
├── IExpression.cs
├── NumberExpression.cs
├── SumExpression.cs
├── ProductExpression.cs
├── InterpreterExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`IExpression.cs`](IExpression.cs) | Expression contract | Defines `Evaluate()` on any node. | Lets a literal or a nested operation serve as an operand. |
| [`NumberExpression.cs`](NumberExpression.cs) | Terminal expression | Returns its stored integer. | Provides leaves of the expression tree. |
| [`SumExpression.cs`](SumExpression.cs) | Nonterminal expression | Evaluates both children and adds the results in a checked context. | Represents one operation without needing to know which node types its children use. |
| [`ProductExpression.cs`](ProductExpression.cs) | Nonterminal expression | Evaluates both children and multiplies the results in a checked context. | Adds a different operation while keeping the tree protocol the same. |
| [`InterpreterExample.cs`](InterpreterExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`IExpression.cs`](IExpression.cs) and [`NumberExpression.cs`](NumberExpression.cs), then read the remaining roles in table order. Read [`InterpreterExample.cs`](InterpreterExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Interpreter
```

1. The runner constructs a sum whose second operand is a product. It also constructs a product whose first operand is a sum.
2. Calling `Evaluate()` on the root asks each child to evaluate itself. The nested nodes combine their operands before returning their results to their parents.
3. The first expression prints 14 and the second prints 20. Both use the same literals and different tree shapes.

## Expected Output

```text
Scenario: Simple mathematical expressions
2 + (3 * 4) = 14
(2 + 3) * 4 = 20
```

## Unit Tests Explained

[Open InterpreterTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/InterpreterTests.cs) to see what the example guarantees.

- `ProductInsideSumEvaluatesFirst` and `ChangingTreeStructureChangesGrouping` check that each tree shape evaluates correctly.
- `EvaluationReportsIntegerOverflow` checks that a calculation outside the integer range is reported.

## When to Use

Use Interpreter when a small, stable grammar maps naturally to objects with evaluation rules.

## When Not to Use

Use direct code for a fixed formula. Use a parser and established expression engine for a substantially wider language.

## Advantages

New syntax roles can introduce their evaluation rule while keeping existing node contracts.

## Disadvantages

Large grammars can lead to many types and expensive deep traversals. Text input also needs parsing and validation.

## Real-World Use Cases

Small filtering languages, rule expressions, and configurable calculations.

## Common Beginner Mistakes

Assuming the example parses text hides where precedence is determined. The grouping here is already encoded in the tree.

## Practical Exercise

Draw the tree for `(5 + 2) * (3 + 1)` using the three existing node types. Predict the result before assembling it with nested constructor calls.

## Related Patterns

- [Composite](../../Structural/Composite/README.md) provides the part-whole structure of many syntax trees.
- [Visitor](../../Behavioral/Visitor/README.md) can place operations outside a stable tree of node types.

## Summary

Let each grammar role interpret one part of a composed expression.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Memento](../Memento/README.md) | [Visitor](../Visitor/README.md) |
