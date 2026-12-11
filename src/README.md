# Source code

## Overview

This folder contains the .NET console project that runs all 23 GoF examples.

## Purpose

Keep the runnable application separate from the test project and the guides that explain the repository as a whole.

## Responsibilities

The source project owns startup, menu and command handling, the pattern catalog, and the sample implementations.

## Folder Structure

Start in [DesignPatterns.Console](DesignPatterns.Console/README.md). Its three areas are Common, Presentation, and Patterns.

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [Program.cs](DesignPatterns.Console/Program.cs) | Compose the application | Creates the registry and passes its console and arguments to the application. |
| [DesignPatterns.Console.csproj](DesignPatterns.Console/DesignPatterns.Console.csproj) | Build the executable | References Spectre.Console and copies the pattern guides and comparison guide. |
| [Patterns](DesignPatterns.Console/Patterns/README.md) | Implement the examples | Each lesson keeps its domain types and the runner that exercises them together. |

## How It Works

The entry point builds the catalog once. The console routes a menu selection or CLI command to a registered runner, which assembles the local example.

## How It Connects to the Application

The solution includes this executable and its xUnit companion. Shared framework settings live at the root. [Solution](../DesignPatterns.slnx) · [Build settings](../Directory.Build.props)

## Learning Guide

1. Open the [console project guide](DesignPatterns.Console/README.md) to see how the areas fit together.
2. Follow one runner from the [pattern collection](DesignPatterns.Console/Patterns/README.md), then look for its fixture in the [test project](../tests/DesignPatterns.Tests/README.md).

## Related Documentation

- [Architecture](../docs/ARCHITECTURE.md)
- [Getting started](../docs/GETTING_STARTED.md)

## Navigation

[Repository home](../README.md) · [Documentation](../docs/README.md) · [Tests](../tests/README.md)
