# Common

## Overview

This folder defines the shared terms used to describe and run the 23 examples.

## Purpose

Let the menu and CLI use one catalog and one runner contract while each demonstration owns its own objects.

## Responsibilities

The catalog validates registrations, keeps their order, and supports category filtering and case-insensitive lookup.

## Folder Structure

The runner interface, category enum, and registry live directly here. The concrete runners live in [Patterns](../Patterns/README.md).

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [IPatternExample.cs](IPatternExample.cs) | Runner contract | Exposes display metadata and accepts a plain-text line writer for the demonstration. |
| [PatternCategory.cs](PatternCategory.cs) | Category enum | Names the three categories used by registry, menus, and CLI summaries. |
| [PatternRegistry.cs](PatternRegistry.cs) | Catalog | Constructs the catalog, rejects duplicate names and undefined categories, and supports lookup and filtering. |

## How It Works

`Program.cs` creates the registry. The application uses its read-only list to browse or run examples, and calls `Find()` for a display name supplied to `--run`.

## How It Connects to the Application

Presentation uses the contract to display metadata and passes the runner an `Action<string>` tied to the active console. [Presentation](../Presentation/README.md)

## Learning Guide

1. Read [IPatternExample.cs](IPatternExample.cs) to see what all examples share.
2. Read [PatternRegistry.cs](PatternRegistry.cs) and follow a registration to a concrete runner.
3. Use [the registry tests](../../../tests/DesignPatterns.Tests/Common/PatternRegistryTests.cs) to see which rules the catalog guarantees.

## Related Documentation

- [Architecture](../../../docs/ARCHITECTURE.md#registry-and-dependencies)
- [Pattern index](../../../docs/PATTERN_INDEX.md)

## Navigation

[Repository home](../../../README.md) · [Console project](../README.md) · [Presentation](../Presentation/README.md)
