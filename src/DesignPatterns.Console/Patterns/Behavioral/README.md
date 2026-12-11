# Behavioral patterns

## Overview

Behavioral patterns account for 11 examples in this collection.

## Purpose

Object collaboration gets difficult when an operation can change policy, when peers need notifications, or when different actions are allowed over time.

A service desk can route a request to the first person who can help, broadcast updates to subscribers, or remember a previous action. The rules decide which objects communicate and when.

## Responsibilities

Runners create a small collaboration and make the result visible. Interfaces and typed events describe the points where participating objects meet.

## Folder Structure

- [Strategy](Strategy/README.md)
- [Iterator](Iterator/README.md)
- [Template Method](TemplateMethod/README.md)
- [Command](Command/README.md)
- [Chain of Responsibility](ChainOfResponsibility/README.md)
- [Observer](Observer/README.md)
- [Mediator](Mediator/README.md)
- [State](State/README.md)
- [Memento](Memento/README.md)
- [Interpreter](Interpreter/README.md)
- [Visitor](Visitor/README.md)

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [Strategy](Strategy/README.md) | Switches how payment fees are calculated while keeping checkout the same. | Payment processing. 🟢 Beginner. [Runner](Strategy/StrategyExample.cs) |
| [Iterator](Iterator/README.md) | Traverses a playlist through independent cursors that hide the underlying collection. | Custom playlist traversal. 🟡 Intermediate. [Runner](Iterator/IteratorExample.cs) |
| [Template Method](TemplateMethod/README.md) | Keeps document processing in a fixed order while subclasses supply a format-specific step. | Document processing workflow. 🟡 Intermediate. [Runner](TemplateMethod/TemplateMethodExample.cs) |
| [Command](Command/README.md) | Represents editor actions as objects that can be executed and undone. | Undoable text edits. 🟡 Intermediate. [Runner](Command/CommandExample.cs) |
| [Chain of Responsibility](ChainOfResponsibility/README.md) | Passes an approval request along linked handlers until one can decide. | Expense approvals. 🟡 Intermediate. [Runner](ChainOfResponsibility/ChainOfResponsibilityExample.cs) |
| [Observer](Observer/README.md) | Notifies subscribed displays when a stock price changes. | Stock price notifications. 🟡 Intermediate. [Runner](Observer/ObserverExample.cs) |
| [Mediator](Mediator/README.md) | Routes messages through a chat room so participants can communicate without peer dependencies. | Chat room communication. 🟡 Intermediate. [Runner](Mediator/MediatorExample.cs) |
| [State](State/README.md) | Delegates order operations to objects that encode the current lifecycle state. | Order lifecycle. 🔴 Advanced. [Runner](State/StateExample.cs) |
| [Memento](Memento/README.md) | Captures editor state as an opaque snapshot that can be restored later. | Editor state restoration. 🔴 Advanced. [Runner](Memento/MementoExample.cs) |
| [Interpreter](Interpreter/README.md) | Evaluates arithmetic expressions by giving each syntax node its own rules. | Simple mathematical expressions. 🔴 Advanced. [Runner](Interpreter/InterpreterExample.cs) |
| [Visitor](Visitor/README.md) | Adds cart calculations through double dispatch across distinct item types. | Shopping cart calculations. 🔴 Advanced. [Runner](Visitor/VisitorExample.cs) |

## How It Works

Start here when the main challenge is deciding who should act, how an action is coordinated, or what state comes next. Read a lesson’s direct C# approach first, then compare the way the roles share the work.

## How It Connects to the Application

The application lists these runners under Behavioral. The same registered display names work with the [CLI](../../../../docs/GETTING_STARTED.md#cli-mode).

## Learning Guide

Start with Strategy to see a single delegation. Follow Iterator, Template Method, Command, and Chain of Responsibility. Then compare Observer and Mediator, and finish with State, Memento, Interpreter, and Visitor.

1. Run and trace [Strategy](Strategy/README.md).
2. Run and trace [Iterator](Iterator/README.md).
3. Run and trace [Template Method](TemplateMethod/README.md).
4. Run and trace [Command](Command/README.md).
5. Run and trace [Chain of Responsibility](ChainOfResponsibility/README.md).
6. Run and trace [Observer](Observer/README.md).
7. Run and trace [Mediator](Mediator/README.md).
8. Run and trace [State](State/README.md).
9. Run and trace [Memento](Memento/README.md).
10. Run and trace [Interpreter](Interpreter/README.md).
11. Run and trace [Visitor](Visitor/README.md).

## Related Documentation

- [Pattern comparisons](../../../../docs/PATTERN_COMPARISON.md)
- [Matching test fixtures](../../../../tests/DesignPatterns.Tests/Behavioral/README.md)

## Navigation

[Repository home](../../../../README.md) · [Pattern index](../../../../docs/PATTERN_INDEX.md) · [Back to categories](../README.md) · [Related patterns](../../../../docs/PATTERN_COMPARISON.md) · [Full learning path](../../../../README.md#learning-path)

Starting from [Strategy](Strategy/README.md) in the full learning path, the neighboring lessons are previous [Adapter](../Structural/Adapter/README.md) and next [Decorator](../Structural/Decorator/README.md).
