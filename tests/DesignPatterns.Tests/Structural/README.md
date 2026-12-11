# Structural tests

## Overview

This folder contains 7 fixtures, one for each structural example.

## Purpose

These fixtures verify observable effects of connecting objects, such as a conversion, wrapped charge, recursive sum, or deferred load.

## Responsibilities

Exercise the distinctive behavior in each example through its public C# types and assert the resulting values, state, or errors.

## Folder Structure

One fixture per pattern sits beside the other tests in this category. The implementation examples follow the same grouping. [Source category guide](../../../src/DesignPatterns.Console/Patterns/Structural/README.md)

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [FacadeTests.cs](FacadeTests.cs) | Checks startup, shutdown, and what happens when the title is invalid. | Read the [Facade lesson](../../../src/DesignPatterns.Console/Patterns/Structural/Facade/README.md) alongside this fixture. |
| [AdapterTests.cs](AdapterTests.cs) | Checks translated whole cents and rejection before a provider call. | Read the [Adapter lesson](../../../src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) alongside this fixture. |
| [DecoratorTests.cs](DecoratorTests.cs) | Checks accumulated labels and costs for composed add-ons. | Read the [Decorator lesson](../../../src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) alongside this fixture. |
| [ProxyTests.cs](ProxyTests.cs) | Checks creation on first display and reuse on later displays. | Read the [Proxy lesson](../../../src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md) alongside this fixture. |
| [CompositeTests.cs](CompositeTests.cs) | Checks recursive sizes, empty directories, and ownership of child lists. | Read the [Composite lesson](../../../src/DesignPatterns.Console/Patterns/Structural/Composite/README.md) alongside this fixture. |
| [BridgeTests.cs](BridgeTests.cs) | Checks basic and advanced controls across interchangeable devices. | Read the [Bridge lesson](../../../src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) alongside this fixture. |
| [FlyweightTests.cs](FlyweightTests.cs) | Checks shared type identity and the color portion of the type key. | Read the [Flyweight lesson](../../../src/DesignPatterns.Console/Patterns/Structural/Flyweight/README.md) alongside this fixture. |

## How It Works

Each fixture sets up a small case, invokes the behavior the lesson describes, and checks the observable outcome. Run the suite with the [documented test command](../../../docs/GETTING_STARTED.md#run-the-tests).

## How It Connects to the Application

The tests reference the application project. The pattern types live in the matching source folder, while [Common tests](../Common/README.md) verify shared CLI and menu behavior.

## Learning Guide

Compare Adapter and Decorator to see how similar-looking wrappers provide different observable guarantees. Then read Composite for recursive behavior.

1. Read [FacadeTests.cs](FacadeTests.cs) and identify the assertion that proves the pattern’s behavior.
2. Read [AdapterTests.cs](AdapterTests.cs) and identify the assertion that proves the pattern’s behavior.
3. Read [DecoratorTests.cs](DecoratorTests.cs) and identify the assertion that proves the pattern’s behavior.

## Related Documentation

- [Test project](../README.md)
- [Source category lessons](../../../src/DesignPatterns.Console/Patterns/Structural/README.md)

## Navigation

[Repository home](../../../README.md) · [Test project](../README.md) · [Pattern index](../../../docs/PATTERN_INDEX.md)
