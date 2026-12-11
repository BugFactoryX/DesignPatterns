# Common tests

## Overview

These fixtures verify the pieces that the interactive and command-line routes share.

## Purpose

Treat browsing and running examples as user-facing behavior, including the output a console receives and the result a CLI command returns.

## Responsibilities

Check catalog metadata, argument handling, continued execution after a failure, summary counts, and navigation to packaged guides.

## Folder Structure

The three fixtures cover registration, CLI command dispatch, and interactive menu choices.

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [PatternRegistryTests.cs](PatternRegistryTests.cs) | Catalog tests | Verifies counts, category filters, unique names, complete metadata, and lookup. |
| [ConsoleApplicationTests.cs](ConsoleApplicationTests.cs) | CLI tests | Captures console output, compares all 23 documented samples, and checks exit codes and summary counts with controlled failures. |
| [InteractiveMenuTests.cs](InteractiveMenuTests.cs) | Menu tests | Feeds keystrokes to the prompts and checks navigation, repeatable runs, failure recovery, and access to packaged guides. |

## How It Works

The fixtures supply a console that writes to a test-owned buffer. The application follows its normal entry routes, so assertions can inspect the resulting text without changing global console state.

## How It Connects to the Application

The documented console text comes from the packaged pattern README sections. The tested entry points and rendering logic live in [Presentation](../../../src/DesignPatterns.Console/Presentation/README.md).

## Learning Guide

1. Read [PatternRegistryTests.cs](PatternRegistryTests.cs) to learn what the catalog promises.
2. Open [ConsoleApplicationTests.cs](ConsoleApplicationTests.cs) and follow a simple `--run` case before reading the run-all failure cases.
3. Finish with [InteractiveMenuTests.cs](InteractiveMenuTests.cs) to see how a test selects options in order.

## Related Documentation

- [Console command guide](../../../docs/GETTING_STARTED.md#cli-mode)
- [Runner contract](../../../src/DesignPatterns.Console/Common/IPatternExample.cs)

## Navigation

[Repository home](../../../README.md) · [Test project](../README.md) · [Source presentation](../../../src/DesignPatterns.Console/Presentation/README.md)
