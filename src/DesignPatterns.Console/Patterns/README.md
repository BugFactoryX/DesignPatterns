# Pattern lessons

## Overview

Each of the 23 examples keeps its implementation, runner, and lesson in the same folder.

## Purpose

Show three ways recurring design problems arise and let learners compare solutions in small, self-contained examples.

## Responsibilities

Each pattern folder owns its C# types and scenario. The runner assembles the objects and writes its observations through the line writer it receives.

## Folder Structure

The categories follow the GoF grouping. Open one category to find its example folders and learning order.

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [Creational](Creational/README.md) | Object creation | How to create, copy, or share objects while keeping construction choices clear. |
| [Structural](Structural/README.md) | Object composition | How to connect, wrap, or combine objects behind useful boundaries. |
| [Behavioral](Behavioral/README.md) | Object collaboration | How to distribute operations, decisions, and changes across objects. |
| [IPatternExample.cs](../Common/IPatternExample.cs) | Runner interface | Defines the metadata and execution method consumed by the console renderer. |

## How It Works

Pick one pattern, read its initial problem, and run its command. Follow the runner into the source files one call at a time, then compare the real output with the lesson.

## How It Connects to the Application

The registry explicitly instantiates each runner. The console project copies the guides into its output so the pattern menu can open a local copy. [Registry](../Common/PatternRegistry.cs) · [Project file](../DesignPatterns.Console.csproj)

## Learning Guide

1. Follow the [repository learning path](../../../README.md#learning-path) if the patterns are new to you.
2. Start with [Builder](Creational/Builder/README.md) for named construction steps or [Strategy](Behavioral/Strategy/README.md) to see interchangeable behavior.
3. Try the exercise and use the lesson's test links to check your reasoning.

## Related Documentation

- [Pattern index](../../../docs/PATTERN_INDEX.md)
- [Pattern lesson template](../../../docs/PATTERN_TEMPLATE.md)
- [Pattern instructions](AGENTS.md)

## Navigation

[Repository home](../../../README.md) · [Console project](../README.md) · [Learning guide](../../../docs/LEARNING_GUIDE.md)
