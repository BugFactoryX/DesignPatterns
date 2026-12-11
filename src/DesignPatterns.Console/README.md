# Console application

## Overview

This executable runs the pattern catalog through a Spectre.Console menu and command-line switches.

## Purpose

Give every pattern the same entry points so its demonstration can focus on the design problem it teaches.

## Responsibilities

Startup composes the application. Common defines how runners are registered. Presentation dispatches and displays the work. Pattern folders own the demonstration and its domain types.

## Folder Structure

The three source folders can be read independently. [Common](Common/README.md) · [Presentation](Presentation/README.md) · [Patterns](Patterns/README.md)

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [Program.cs](Program.cs) | Entry point | Creates the registry, supplies the console, and returns the application exit code. |
| [DesignPatterns.Console.csproj](DesignPatterns.Console.csproj) | Executable and content | Copies the pattern guides and comparison guide into the build and publish directories. |
| [GlobalUsings.cs](GlobalUsings.cs) | Imports | Lists the namespaces available to files in this C# project. |
| [ConsoleApplication.cs](Presentation/ConsoleApplication.cs) | Command and menu entry | Routes no-argument startup to the menu or dispatches the requested CLI operation. |

## How It Works

`Program.cs` creates `ConsoleApplication`. That application checks terminal capability or matches a CLI switch, then uses a renderer to run and display examples from the catalog.

## How It Connects to the Application

The xUnit project references this executable to verify both its pattern behavior and its entry points. [Tests](../../tests/DesignPatterns.Tests/README.md)

## Learning Guide

1. Trace [Program.cs](Program.cs) into [ConsoleApplication.cs](Presentation/ConsoleApplication.cs).
2. Open [PatternRegistry.cs](Common/PatternRegistry.cs) and follow a familiar runner such as [StrategyExample.cs](Patterns/Behavioral/Strategy/StrategyExample.cs).
3. Compare your reading with the [architecture walkthrough](../../docs/ARCHITECTURE.md#startup-and-execution).

## Related Documentation

- [Console development instructions](AGENTS.md)
- [Getting started](../../docs/GETTING_STARTED.md)

## Navigation

[Repository home](../../README.md) · [Source code](../README.md) · [Pattern index](../../docs/PATTERN_INDEX.md)
