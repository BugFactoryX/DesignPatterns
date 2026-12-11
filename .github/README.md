# GitHub repository support

## Overview

This folder contains the GitHub Actions workflow and the repository's Copilot entry point.

## Purpose

Make repository-specific guidance and build checks discoverable on GitHub.

## Responsibilities

The workflow owns automated verification. The Copilot entry point directs contributors to the canonical repository instructions.

## Folder Structure

The workflow lives in [workflows](workflows/README.md). The Copilot entry point sits at this level.

## Components

| Component | Responsibility | Explanation |
| --- | --- | --- |
| [copilot-instructions.md](copilot-instructions.md) | Contributor guidance | Routes Copilot to AGENTS.md and its task-specific documents. |
| [ci.yml](workflows/ci.yml) | CI definition | Restores, builds, tests, and smoke-tests the console catalog on Ubuntu. |

## How It Works

The workflow responds to pushes and pull requests. The guidance file points back to the same engineering rules that apply when working locally.

## How It Connects to the Application

The [root README](../README.md#testing) links to the workflow, and the [contributing guide](../CONTRIBUTING.md#verification) explains the corresponding local checks.

## Learning Guide

1. Read the [workflow walkthrough](workflows/README.md) to understand the order of checks.
2. Use the [repository instructions](../AGENTS.md) to find the required guidance for a change.

## Related Documentation

- [Local verification](../CONTRIBUTING.md#verification)
- [Engineering guidelines](../docs/engineering-guidelines.md)

## Navigation

[Repository home](../README.md) · [Workflows](workflows/README.md) · [Documentation](../docs/README.md)
