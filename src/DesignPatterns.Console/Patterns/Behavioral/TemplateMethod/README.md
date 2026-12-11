# Template Method

## Overview

Plain text and Markdown inputs run through the same document processing sequence.

## Category

[Behavioral](../README.md)

## Difficulty

**Intermediate**. Identify the fixed sequence and the overridable extraction step.

## Intent

Keeps document processing in a fixed order while subclasses supply a format-specific step.

## Problem

Two processors need the same input validation, normalization, and output framing. Their format-specific extraction rules differ.

## Without the Pattern

A dedicated function for each format can repeat the workflow. A later validation change then needs to be applied consistently to each function.

```csharp
ArgumentException.ThrowIfNullOrWhiteSpace(source);
var text = source.Trim().ReplaceLineEndings(" ");
return $"Processed document: {text}";
```

## Solution

DocumentProcessor.Process fixes the order of validation, normalization, extraction, and output framing. The subclasses override only ExtractContent.

## UML Class Diagram

```mermaid
classDiagram
    class DocumentProcessor {
        <<abstract>>
        +Process(string source) string
        #ExtractContent(string normalized) string
    }
    class PlainTextProcessor {
        #ExtractContent(string normalized) string
    }
    class MarkdownProcessor {
        #ExtractContent(string normalized) string
    }
    DocumentProcessor <|-- PlainTextProcessor
    DocumentProcessor <|-- MarkdownProcessor
```

## Pattern Participants

- [`DocumentProcessor`](DocumentProcessor.cs) owns the fixed workflow and declares the format-specific step.
- [`PlainTextProcessor`](PlainTextProcessor.cs) joins normalized lines for display.
- [`MarkdownProcessor`](MarkdownProcessor.cs) extracts the first line and removes a level-one heading marker.
- [`TemplateMethodExample`](TemplateMethodExample.cs) creates and runs the scenario.

## Folder Structure

```text
TemplateMethod/
├── DocumentProcessor.cs
├── PlainTextProcessor.cs
├── MarkdownProcessor.cs
├── TemplateMethodExample.cs
└── README.md
```

## Implementation

Both subclasses are used through the base Process method, which always normalizes input before the hook runs.

```csharp
DocumentProcessor processor = new MarkdownProcessor();
var heading = processor.Process("# Release Notes\nBody text.");
```

## Execution Example

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run "Template Method"
```

## Expected Output

```text
Scenario: Document processing workflow
Processed document: Plain text continues.
Processed document: Release Notes
```

## When to Use

Use Template Method when several implementations should share the same sequence and differ in a small set of steps.

## When Not to Use

Use a single function for one format. Pass a strategy into the function if the variation needs to change at runtime.

## Advantages

Validation and order are defined once and exercised by every subclass.

## Disadvantages

Inherited hooks are tied to the base workflow and can become harder to change when many subclasses depend on them.

## Real-World Use Cases

File import workflows, test fixtures with a common lifecycle, and report generation.

## Common Mistakes

Letting a subclass override the entire template can bypass validation and change the step order.

## Related Patterns

- [Strategy](../../Behavioral/Strategy/README.md) composes an interchangeable algorithm at runtime.
- [Factory Method](../../Creational/FactoryMethod/README.md) uses an overridable creation hook within a workflow.

## Summary

Keep the workflow invariant in the base method and expose hooks only where steps genuinely vary.
