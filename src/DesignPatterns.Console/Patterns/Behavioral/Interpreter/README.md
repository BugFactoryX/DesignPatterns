# Interpreter

## Overview

Expression nodes evaluate the same numbers with two different groupings.

## Category

[Behavioral](../README.md)

## Difficulty

**Advanced**. Read a grammar and map recursive evaluation to its expression tree.

## Intent

Evaluates arithmetic expressions by giving each syntax node its own rules.

## Problem

A fixed formula cannot represent user-chosen operands and nesting. A small expression language needs a representation that can be evaluated repeatedly.

## Without the Pattern

Write a literal computation if the formula is fixed. A caller then has to change source code to change its structure.

```csharp
var value = 2 + (3 * 4);
```

## Solution

Model the grammar as number, sum, and product expressions. A number returns its value. A binary expression evaluates each operand and then applies its operation. The example constructs the syntax tree directly.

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
- [`ProductExpression`](ProductExpression.cs) evaluates and multiplies its two operands.
- [`InterpreterExample`](InterpreterExample.cs) creates and runs the scenario.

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

## Implementation

The children of each operation define the grouping. The same interface works for a single number and for a complete expression.

```csharp
IExpression expression = new SumExpression(
    new NumberExpression(2),
    new ProductExpression(new NumberExpression(3), new NumberExpression(4)));
var result = expression.Evaluate();
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run Interpreter
```

## Expected Output

```text
Scenario: Simple mathematical expressions
2 + (3 * 4) = 14
(2 + 3) * 4 = 20
```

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

## Common Mistakes

Assuming the example parses text hides where precedence is determined. The grouping here is already encoded in the tree.

## Related Patterns

- [Composite](../../Structural/Composite/README.md) provides the part-whole structure of many syntax trees.
- [Visitor](../../Behavioral/Visitor/README.md) can place operations outside a stable tree of node types.

## Summary

Let each grammar role interpret one part of a composed expression.
