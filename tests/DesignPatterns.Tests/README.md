# DesignPatterns test project

## Overview

The xUnit project exercises pattern behavior and the common entry routes through the console project reference.

## Purpose

Make the examples' guarantees reproducible and help learners see how a design choice changes an observable result.

## Responsibilities

Pattern tests cover each example's distinctive behavior. Common tests verify registration, command arguments, captured output, failure reporting, and menu navigation.

## Folder Structure

The category folders mirror the implementation. Common contains fixtures that act on the application as a whole.

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [Creational](Creational/README.md) | Creation fixtures | Verify construction, family compatibility, identity, and independence after copying. |
| [Structural](Structural/README.md) | Composition fixtures | Verify delegation, wrapping, shared types, and composite totals. |
| [Behavioral](Behavioral/README.md) | Collaboration fixtures | Verify routing, state transitions, switching, and delivery order. |
| [Common](Common/README.md) | Application fixtures | Verify menu choices, catalog behavior, and CLI results. |
| [GlobalUsings.cs](GlobalUsings.cs) | Test namespace imports | Keeps imports owned by this project, including xUnit and the tested types. |

## How It Works

From the repository root, run:

```bash
dotnet test DesignPatterns.slnx -c Release
```

A typical test arranges a small example, calls the operation, and asserts the resulting state or output.

## How It Connects to the Application

The project references the console executable. CI builds Release, executes the suite, and then smoke-tests the catalog through the CLI. [CI workflow](../../.github/workflows/ci.yml)

## Learning Guide

1. Read [StrategyTests.cs](Behavioral/StrategyTests.cs) to see one context exercised with several implementations.
2. Read [ProxyTests.cs](Structural/ProxyTests.cs) to see how a test verifies lazy behavior through an observable load count.
3. Save [Common](Common/README.md) for when you want to understand the CLI or menu contract.

## Related Documentation

- [Test instructions](AGENTS.md)
- [Run the tests](../../docs/GETTING_STARTED.md#run-the-tests)

## Navigation

[Repository home](../../README.md) · [All tests](../README.md) · [Pattern index](../../docs/PATTERN_INDEX.md)
