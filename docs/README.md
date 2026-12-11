# Documentation

## Overview

The central guides explain how to learn the patterns, run the console, and extend its documentation.

## Purpose

Give readers one place to choose the next guide while keeping each pattern lesson close to the code it explains.

## Responsibilities

This folder owns the shared explanations of C# concepts, architecture, console usage, pattern comparison, and project conventions.

## Folder Structure

Start with the learning and setup guides. Use the architecture, comparison, and contribution documents when you need more detail.

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [Getting Started](GETTING_STARTED.md) | Setup and commands | Walks through installation, menus, CLI commands, tests, and publishing. |
| [Learning Guide](LEARNING_GUIDE.md) | C# foundations | Explains the language and design ideas used in the lessons. |
| [Architecture](ARCHITECTURE.md) | Application flow | Explains the boundary between presentation and pattern code in the console project. |
| [Pattern Index](PATTERN_INDEX.md) | Catalog lookup | Links to all 23 lessons and runnable source files. |
| [Pattern Comparison](PATTERN_COMPARISON.md) | Design decisions | Compares patterns that look similar or solve related problems. |
| [Pattern Template](PATTERN_TEMPLATE.md) | Lesson structure | Documents what belongs in a pattern lesson and how to verify it. |
| [Roadmap](ROADMAP.md) | Learning scope | Distinguishes the current catalog from future learning topics. |
| [Engineering Guidelines](engineering-guidelines.md) | Project standards | Contains the implementation and review rules. |
| [Governance Migration](GOVERNANCE_MIGRATION.md) | Rule provenance | Records how the engineering rules apply to this repository. |

## How It Works

Read a shared concept here, then open a [pattern lesson](../src/DesignPatterns.Console/Patterns/README.md) to see it in C# and run it. Return to the comparisons when two solutions seem to overlap.

## How It Connects to the Application

The project packages the comparison guide alongside the application. Individual pattern guides are packaged from their source folders. [Architecture](ARCHITECTURE.md#registry-and-dependencies)

## Learning Guide

1. Read the [learning guide](LEARNING_GUIDE.md), then follow the [learning path](../README.md#learning-path).
2. Use [Getting Started](GETTING_STARTED.md) to run your first example and open its lesson from the menu.
3. After trying two or more patterns, compare their contracts and trade-offs in [Pattern Comparison](PATTERN_COMPARISON.md).

## Related Documentation

- [Contribution checks](../CONTRIBUTING.md#verification)
- [Pattern lessons](../src/DesignPatterns.Console/Patterns/README.md)

## Navigation

[Repository home](../README.md) · [Pattern index](PATTERN_INDEX.md) · [Roadmap](ROADMAP.md)
