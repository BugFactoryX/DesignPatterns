# Creational tests

## Overview

This folder contains 5 fixtures, one for each creational example.

## Purpose

These fixtures verify how construction decisions affect the returned objects, which properties they share, and which state stays independent.

## Responsibilities

Exercise the distinctive behavior in each example through its public C# types and assert the resulting values, state, or errors.

## Folder Structure

One fixture per pattern sits beside the other tests in this category. The implementation examples follow the same grouping. [Source category guide](../../../src/DesignPatterns.Console/Patterns/Creational/README.md)

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [BuilderTests.cs](BuilderTests.cs) | Checks selected parts, validation, and an earlier build after reconfiguration. | Read the [Builder lesson](../../../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) alongside this fixture. |
| [PrototypeTests.cs](PrototypeTests.cs) | Checks equivalent data and edits to independent copies. | Read the [Prototype lesson](../../../src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md) alongside this fixture. |
| [FactoryMethodTests.cs](FactoryMethodTests.cs) | Checks email and SMS selection and validation in their common workflow. | Read the [Factory Method lesson](../../../src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) alongside this fixture. |
| [AbstractFactoryTests.cs](AbstractFactoryTests.cs) | Checks that one factory creates a consistent control family. | Read the [Abstract Factory lesson](../../../src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) alongside this fixture. |
| [SingletonTests.cs](SingletonTests.cs) | Checks sharing across callers and during parallel access. | Read the [Singleton lesson](../../../src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md) alongside this fixture. |

## How It Works

Each fixture sets up a small case, invokes the behavior the lesson describes, and checks the observable outcome. Run the suite with the [documented test command](../../../docs/GETTING_STARTED.md#run-the-tests).

## How It Connects to the Application

The tests reference the application project. The pattern types live in the matching source folder, while [Common tests](../Common/README.md) verify shared CLI and menu behavior.

## Learning Guide

Start with Builder to see how a test inspects a finished product. Compare Prototype's independent copy and Singleton's shared identity.

1. Read [BuilderTests.cs](BuilderTests.cs) and identify the assertion that proves the pattern’s behavior.
2. Read [PrototypeTests.cs](PrototypeTests.cs) and identify the assertion that proves the pattern’s behavior.
3. Read [FactoryMethodTests.cs](FactoryMethodTests.cs) and identify the assertion that proves the pattern’s behavior.

## Related Documentation

- [Test project](../README.md)
- [Source category lessons](../../../src/DesignPatterns.Console/Patterns/Creational/README.md)

## Navigation

[Repository home](../../../README.md) · [Test project](../README.md) · [Pattern index](../../../docs/PATTERN_INDEX.md)
