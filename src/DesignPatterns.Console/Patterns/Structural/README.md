# Structural patterns

## Overview

Structural patterns account for 7 examples in this collection.

## Purpose

Object composition gets difficult when interfaces differ, when a group should behave like one item, or when behavior needs an optional wrapper.

A travel adapter lets a familiar charger meet a different outlet. Other structural patterns decide how to assemble or wrap pieces without changing how the caller talks to them.

## Responsibilities

A pattern contract gives callers one way to use wrapped or grouped objects. Concrete classes own the actual work and wrappers decide when or how to delegate.

## Folder Structure

- [Facade](Facade/README.md)
- [Adapter](Adapter/README.md)
- [Decorator](Decorator/README.md)
- [Proxy](Proxy/README.md)
- [Composite](Composite/README.md)
- [Bridge](Bridge/README.md)
- [Flyweight](Flyweight/README.md)

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [Facade](Facade/README.md) | Coordinates home theater devices through a small task-oriented interface. | Starting and stopping a home theater. 🟢 Beginner. [Runner](Facade/FacadeExample.cs) |
| [Adapter](Adapter/README.md) | Translates a payment contract into the interface of a legacy provider. | Legacy payment provider integration. 🟢 Beginner. [Runner](Adapter/AdapterExample.cs) |
| [Decorator](Decorator/README.md) | Adds coffee options by wrapping a drink through the same component interface. | Coffee customization. 🟢 Beginner. [Runner](Decorator/DecoratorExample.cs) |
| [Proxy](Proxy/README.md) | Uses an image stand-in to defer loading until the first display. | Lazy-loaded image. 🟢 Beginner. [Runner](Proxy/ProxyExample.cs) |
| [Composite](Composite/README.md) | Treats files and directories uniformly in a recursive hierarchy. | File and directory sizes. 🟡 Intermediate. [Runner](Composite/CompositeExample.cs) |
| [Bridge](Bridge/README.md) | Lets remote controls and devices vary independently through a shared device contract. | Remote controls for a television and a radio. 🟡 Intermediate. [Runner](Bridge/BridgeExample.cs) |
| [Flyweight](Flyweight/README.md) | Shares immutable tree types while each tree stores its own position. | Shared tree types in a forest. 🟡 Intermediate. [Runner](Flyweight/FlyweightExample.cs) |

## How It Works

Start here when the objects already exist but their connections, access, or combined behavior need to change. Read a lesson’s direct C# approach first, then compare the way the roles share the work.

## How It Connects to the Application

The application lists these runners under Structural. The same registered display names work with the [CLI](../../../../docs/GETTING_STARTED.md#cli-mode).

## Learning Guide

Begin with Facade for a single task entry point. Compare Adapter, Decorator, and Proxy to see three different reasons to wrap an object. Read Composite and Bridge before Flyweight.

1. Run and trace [Facade](Facade/README.md).
2. Run and trace [Adapter](Adapter/README.md).
3. Run and trace [Decorator](Decorator/README.md).
4. Run and trace [Proxy](Proxy/README.md).
5. Run and trace [Composite](Composite/README.md).
6. Run and trace [Bridge](Bridge/README.md).
7. Run and trace [Flyweight](Flyweight/README.md).

## Related Documentation

- [Pattern comparisons](../../../../docs/PATTERN_COMPARISON.md)
- [Matching test fixtures](../../../../tests/DesignPatterns.Tests/Structural/README.md)

## Navigation

[Repository home](../../../../README.md) · [Pattern index](../../../../docs/PATTERN_INDEX.md) · [Back to categories](../README.md) · [Related patterns](../../../../docs/PATTERN_COMPARISON.md) · [Full learning path](../../../../README.md#learning-path)

Starting from [Facade](Facade/README.md) in the full learning path, the neighboring lessons are previous [Prototype](../Creational/Prototype/README.md) and next [Adapter](Adapter/README.md).
