# GitHub Actions workflows

## Overview

The CI workflow runs the repository's repeatable verification on an Ubuntu runner.

## Purpose

Check that the solution builds, its tests pass, and the executable can run every example on GitHub Actions.

## Responsibilities

The workflow owns its triggers, SDK setup, restore, Release build, tests, and the command-line smoke run.

## Folder Structure

The workflow has one verification job in [ci.yml](ci.yml).

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [ci.yml](ci.yml) | Workflow definition | Runs on push and pull request. Checks out read-only contents and installs the .NET 10 SDK. |
| [DesignPatterns.slnx](../../DesignPatterns.slnx) | Solution entry | Includes the console executable and the xUnit project for restore, build, and test. |
| [ConsoleApplication.cs](../../src/DesignPatterns.Console/Presentation/ConsoleApplication.cs) | Smoke test entry | Maps the aggregated `--run-all` result to a process exit code. |

## How It Works

The job restores packages, builds Release, runs the test suite without rebuilding, then invokes `--run-all`. Any example failure makes the smoke command exit with code `1`.

## How It Connects to the Application

Build and test commands use the same solution as local development. The smoke command uses the application catalog to run all 23 examples. [Local commands](../../CONTRIBUTING.md#verification)

## Learning Guide

1. Read [ci.yml](ci.yml) from its triggers down to the verification steps.
2. Compare those steps with [Getting Started](../../docs/GETTING_STARTED.md#run-the-tests), then run the equivalent commands locally.
3. For a failed check, identify whether the log refers to restore, build, xUnit, or an example's execution.

## Related Documentation

- [Test project](../../tests/DesignPatterns.Tests/README.md)
- [CLI exit codes](../../docs/GETTING_STARTED.md#cli-mode)

## Navigation

[Repository home](../../README.md) · [GitHub support](../README.md) · [Testing overview](../../README.md#testing)
