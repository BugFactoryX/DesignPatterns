# Behavioral tests

## Overview

This folder contains 11 fixtures, one for each behavioral example.

## Purpose

These fixtures verify what collaborating objects do over time, including action order, valid transitions, and how an operation reaches its destination.

## Responsibilities

Exercise the distinctive behavior in each example through its public C# types and assert the resulting values, state, or errors.

## Folder Structure

One fixture per pattern sits beside the other tests in this category. The implementation examples follow the same grouping. [Source category guide](../../../src/DesignPatterns.Console/Patterns/Behavioral/README.md)

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [StrategyTests.cs](StrategyTests.cs) | Checks switching fee algorithms and shared amount validation. | Read the [Strategy lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) alongside this fixture. |
| [IteratorTests.cs](IteratorTests.cs) | Checks traversal order, independent cursors, and cursor bounds. | Read the [Iterator lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/Iterator/README.md) alongside this fixture. |
| [TemplateMethodTests.cs](TemplateMethodTests.cs) | Checks normalization, format-specific extraction, and the shared input guard. | Read the [Template Method lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md) alongside this fixture. |
| [CommandTests.cs](CommandTests.cs) | Checks reverse undo order and safe handling of invalid reversals. | Read the [Command lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md) alongside this fixture. |
| [ChainOfResponsibilityTests.cs](ChainOfResponsibilityTests.cs) | Checks the first eligible approver, declines, and invalid amounts. | Read the [Chain of Responsibility lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/README.md) alongside this fixture. |
| [ObserverTests.cs](ObserverTests.cs) | Checks subscriptions, FIFO delivery, reentrancy, and callback recovery. | Read the [Observer lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) alongside this fixture. |
| [MediatorTests.cs](MediatorTests.cs) | Checks delivery to other peers and rejection of an outsider. | Read the [Mediator lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md) alongside this fixture. |
| [StateTests.cs](StateTests.cs) | Checks permitted transitions and rejection in terminal states. | Read the [State lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/State/README.md) alongside this fixture. |
| [MementoTests.cs](MementoTests.cs) | Checks restoration and ownership of an opaque snapshot. | Read the [Memento lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/Memento/README.md) alongside this fixture. |
| [InterpreterTests.cs](InterpreterTests.cs) | Checks grouping and overflow for expression trees. | Read the [Interpreter lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/README.md) alongside this fixture. |
| [VisitorTests.cs](VisitorTests.cs) | Checks pricing and fulfillment for physical and digital items. | Read the [Visitor lesson](../../../src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md) alongside this fixture. |

## How It Works

Each fixture sets up a small case, invokes the behavior the lesson describes, and checks the observable outcome. Run the suite with the [documented test command](../../../docs/GETTING_STARTED.md#run-the-tests).

## How It Connects to the Application

The tests reference the application project. The pattern types live in the matching source folder, while [Common tests](../Common/README.md) verify shared CLI and menu behavior.

## Learning Guide

Read Strategy to see controlled substitution, then compare Observer's delivery order with Command's undo order. Study State and Visitor after those simpler paths.

1. Read [StrategyTests.cs](StrategyTests.cs) and identify the assertion that proves the pattern’s behavior.
2. Read [IteratorTests.cs](IteratorTests.cs) and identify the assertion that proves the pattern’s behavior.
3. Read [TemplateMethodTests.cs](TemplateMethodTests.cs) and identify the assertion that proves the pattern’s behavior.

## Related Documentation

- [Test project](../README.md)
- [Source category lessons](../../../src/DesignPatterns.Console/Patterns/Behavioral/README.md)

## Navigation

[Repository home](../../../README.md) · [Test project](../README.md) · [Pattern index](../../../docs/PATTERN_INDEX.md)
