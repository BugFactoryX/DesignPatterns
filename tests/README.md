# Tests

## Overview

This folder contains the xUnit test project for the console application and its pattern examples.

## Purpose

Keep runnable examples and automated checks separate. A test describes observable behavior a reader can compare with the application.

## Responsibilities

The test project covers the pattern implementations and the shared catalog, CLI, and menu routes.

## Folder Structure

[DesignPatterns.Tests](DesignPatterns.Tests/README.md) mirrors the three pattern categories and adds a Common area for application checks.

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [DesignPatterns.Tests.csproj](DesignPatterns.Tests/DesignPatterns.Tests.csproj) | Test project | References the console project and declares the test dependencies. |
| [Pattern fixtures](DesignPatterns.Tests/README.md) | Behavior checks | Verify examples such as independent document copies, notification order, and interchangeable payment policies. |
| [Common fixtures](DesignPatterns.Tests/Common/README.md) | Application checks | Verify the shared catalog, command results, and interactive navigation. |

## How It Works

Run the xUnit project from the repository root. Start a test by reading its expected outcome, then trace how it sets up and invokes the feature.

## How It Connects to the Application

The console remains the executable entry point. The tests reference the same project so they exercise the implementation behind the examples. [Source guide](../src/README.md)

## Learning Guide

1. Open an example lesson and follow the link under **Unit Tests Explained**.
2. Find the relevant structure in the [test project guide](DesignPatterns.Tests/README.md).
3. Run the documented [test command](../docs/GETTING_STARTED.md#run-the-tests) and compare the result with your prediction.

## Related Documentation

- [Contribution checks](../CONTRIBUTING.md#verification)
- [CI workflow documentation](../.github/workflows/README.md)

## Navigation

[Repository home](../README.md) · [Source code](../src/README.md) · [Pattern index](../docs/PATTERN_INDEX.md)
