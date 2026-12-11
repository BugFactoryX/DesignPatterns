# Creational patterns

## Overview

Creational patterns account for 5 examples in this collection.

## Purpose

Construction gets difficult when a product needs several setup steps, when multiple products must match, or when callers need independent copies.

Think of buying a PC. You might configure one machine, order a matching set of accessories, copy a starting configuration, or reuse shared settings.

## Responsibilities

These examples show different construction policies. Each runner decides what to assemble and the product types hold the results.

## Folder Structure

- [Builder](Builder/README.md)
- [Prototype](Prototype/README.md)
- [Factory Method](FactoryMethod/README.md)
- [Abstract Factory](AbstractFactory/README.md)
- [Singleton](Singleton/README.md)

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [Builder](Builder/README.md) | Assembles a configurable computer through named construction steps. | Computer configuration. 🟢 Beginner. [Runner](Builder/BuilderExample.cs) |
| [Prototype](Prototype/README.md) | Creates a new document by copying an existing document and its paragraphs. | Document cloning. 🟢 Beginner. [Runner](Prototype/PrototypeExample.cs) |
| [Factory Method](FactoryMethod/README.md) | Lets creator subclasses choose the product used by a shared workflow. | Notification delivery. 🟡 Intermediate. [Runner](FactoryMethod/FactoryMethodExample.cs) |
| [Abstract Factory](AbstractFactory/README.md) | Creates related products through a family-specific factory. | Cross-platform settings screen. 🟡 Intermediate. [Runner](AbstractFactory/AbstractFactoryExample.cs) |
| [Singleton](Singleton/README.md) | Provides one lazily initialized, thread-safe application configuration. | Shared application configuration. 🟡 Intermediate. [Runner](Singleton/SingletonExample.cs) |

## How It Works

Start here when the calling code has to make too many decisions about which objects to create. Read a lesson’s direct C# approach first, then compare the way the roles share the work.

## How It Connects to the Application

The application lists these runners under Creational. The same registered display names work with the [CLI](../../../../docs/GETTING_STARTED.md#cli-mode).

## Learning Guide

Follow Builder and Prototype first for one product. Factory Method varies one chosen product, then Abstract Factory varies a family. Study Singleton last to see when identity matters.

1. Run and trace [Builder](Builder/README.md).
2. Run and trace [Prototype](Prototype/README.md).
3. Run and trace [Factory Method](FactoryMethod/README.md).
4. Run and trace [Abstract Factory](AbstractFactory/README.md).
5. Run and trace [Singleton](Singleton/README.md).

## Related Documentation

- [Pattern comparisons](../../../../docs/PATTERN_COMPARISON.md)
- [Matching test fixtures](../../../../tests/DesignPatterns.Tests/Creational/README.md)

## Navigation

[Repository home](../../../../README.md) · [Pattern index](../../../../docs/PATTERN_INDEX.md) · [Back to categories](../README.md) · [Related patterns](../../../../docs/PATTERN_COMPARISON.md) · [Full learning path](../../../../README.md#learning-path)

Starting from [Builder](Builder/README.md) in the full learning path, the neighboring lessons are next [Prototype](Prototype/README.md).
