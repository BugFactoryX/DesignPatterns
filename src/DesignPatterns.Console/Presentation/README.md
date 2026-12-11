# Presentation

## Overview

Presentation translates keystrokes or command-line arguments into runnable examples and displays their results.

## Purpose

Keep terminal interactions and formatting together, so pattern types can concentrate on the roles they teach.

## Responsibilities

This folder owns terminal capability checks, menu navigation, CLI dispatch, execution reporting, and lookup of guides in the application output directory.

## Folder Structure

Four files separate command routing, the main menu, pattern browsing, and rendering.

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [ConsoleApplication.cs](ConsoleApplication.cs) | Entry routing | Dispatches CLI options, checks ANSI and interactivity for the menu, and returns typed exit decisions. |
| [MainMenu.cs](MainMenu.cs) | Top-level menu | Offers categories, the complete catalog, comparison guide, all examples, About, and Exit. |
| [PatternMenu.cs](PatternMenu.cs) | Category and pattern navigation | Turns repeated choices to run or read a guide into renderer calls. |
| [PatternRenderer.cs](PatternRenderer.cs) | Formatting and execution boundary | Displays details and output, reports failures, counts run-all results, and loads packaged Markdown. |

## How It Works

The application passes the same console to the menus and renderer. When a runner executes, the renderer supplies a line writer targeting that console. It catches an execution failure at this boundary and reports the outcome.

## How It Connects to the Application

The menus and CLI share [the registry](../Common/PatternRegistry.cs). The renderer resolves guides beside the executable and sends their Markdown to the terminal as text.

## Learning Guide

1. Begin with [the getting started guide](../../../docs/GETTING_STARTED.md#interactive-mode) and run one example.
2. Follow [MainMenu.cs](MainMenu.cs) into [PatternMenu.cs](PatternMenu.cs) for the interactive path.
3. Compare the CLI path in [ConsoleApplication.cs](ConsoleApplication.cs), then read [PatternRenderer.cs](PatternRenderer.cs) to see the shared behavior.

## Related Documentation

- [Architecture flow](../../../docs/ARCHITECTURE.md#startup-and-execution)
- [Application tests](../../../tests/DesignPatterns.Tests/Common/README.md)

## Navigation

[Repository home](../../../README.md) · [Console project](../README.md) · [Common](../Common/README.md)
