# Template Method

## Pattern Overview

Plain text and Markdown inputs run through the same document processing sequence.

**Category** [Behavioral](../README.md)

## Difficulty

🟡 **Intermediate**. Identify the fixed sequence and the overridable extraction step.

## Prerequisites

Know how a base class can call a protected method implemented by a subclass. Strategy is a useful contrast for choosing behavior through composition. [Refresh the relevant C# concept](../../../../../docs/LEARNING_GUIDE.md#abstract-classes-and-inheritance).

## Intent

Keeps document processing in a fixed order while subclasses supply a format-specific step.

## The Problem

Two processors need the same input validation, normalization, and output framing. Their format-specific extraction rules differ.

## Real-World Analogy

A kitchen prepares different sandwiches by following the same order: prepare the ingredients, choose the filling, and wrap the result. The filling changes while the order of work stays fixed.

## Without the Pattern

A dedicated function for each format can repeat the workflow.

```csharp
ArgumentException.ThrowIfNullOrWhiteSpace(source);
var text = source.Trim().ReplaceLineEndings(" ");
return $"Processed document: {text}";
```

## Why the Previous Solution Becomes a Problem

A separate function per document format is clear at first. Repeating trimming and validation in each function makes it easy for a later formatting change to be applied to one format and missed in another.

## With the Pattern

`DocumentProcessor.Process()` owns the workflow. It validates and normalizes input, calls the subclass's `ExtractContent()`, and formats the result in the same order for every document type.

```csharp
DocumentProcessor processor = new MarkdownProcessor();
var heading = processor.Process("# Release Notes\nBody text.");
```

[Full runnable example](TemplateMethodExample.cs)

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

The runnable example connects the roles for this scenario. The file table covers every participating source file.

## Folder Structure

```text
TemplateMethod/
├── DocumentProcessor.cs
├── PlainTextProcessor.cs
├── MarkdownProcessor.cs
├── TemplateMethodExample.cs
└── README.md
```

## File-by-File Explanation

| File | Pattern role | Responsibility | Why it exists |
| --- | --- | --- | --- |
| [`DocumentProcessor.cs`](DocumentProcessor.cs) | Abstract class | Defines `Process()` and calls the required `ExtractContent()` step. | Keeps validation and order consistent for all formats. |
| [`PlainTextProcessor.cs`](PlainTextProcessor.cs) | Concrete subclass | Flattens normalized lines into one line. | Supplies only the format-specific part of plain-text processing. |
| [`MarkdownProcessor.cs`](MarkdownProcessor.cs) | Concrete subclass | Extracts the first line and strips a leading `# ` when present. | Supplies the Markdown-specific behavior within the same workflow. |
| [`TemplateMethodExample.cs`](TemplateMethodExample.cs) | Demonstration | Runs the scenario and writes its observable results. | Shows the sequence a caller can repeat. |

Start with [`DocumentProcessor.cs`](DocumentProcessor.cs) and [`PlainTextProcessor.cs`](PlainTextProcessor.cs), then read the remaining roles in table order. Read [`TemplateMethodExample.cs`](TemplateMethodExample.cs) last to trace the setup and calls.

## Step-by-Step Execution

From the repository root, run the example with the CLI.

```bash
dotnet run --project src/DesignPatterns.Console -- --run "Template Method"
```

1. The runner creates a `PlainTextProcessor` and a `MarkdownProcessor`, both exposed through `DocumentProcessor`.
2. Each call to `Process()` rejects blank input and normalizes line endings after trimming. The base method then calls the appropriate `ExtractContent()` override.
3. The plain-text implementation flattens lines. The Markdown implementation reads the first line and removes its level-one heading marker. The base workflow adds the same output prefix to both.

## Expected Output

```text
Scenario: Document processing workflow
Processed document: Plain text continues.
Processed document: Release Notes
```

## Unit Tests Explained

[Open TemplateMethodTests.cs](../../../../../tests/DesignPatterns.Tests/Behavioral/TemplateMethodTests.cs) to see what the example guarantees.

- `PlainTextProcessorNormalizesLineEndingsBeforeFlatteningThem` checks the order of normalization and flattening.
- `MarkdownProcessorReceivesTrimmedInputAndExtractsTheHeading` checks the Markdown hook's input and result.
- `WorkflowRejectsWhitespaceBeforeExtraction` checks the shared guard.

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

## Common Beginner Mistakes

Letting a subclass override the entire template can bypass validation and change the step order.

## Practical Exercise

Sketch a subclass that returns the number of normalized lines as text. Predict the full `Process()` result for a document with two content lines, and identify which steps the subclass inherits.

## Related Patterns

- [Strategy](../../Behavioral/Strategy/README.md) composes an interchangeable algorithm at runtime.
- [Factory Method](../../Creational/FactoryMethod/README.md) uses an overridable creation hook within a workflow.

## Summary

Keep the workflow invariant in the base method and expose hooks only where steps genuinely vary.

## Navigation

[Repository home](../../../../../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Back to Behavioral](../README.md) · [Learning path](../../../../../README.md#learning-path) · [Related patterns](#related-patterns)

| Previous pattern | Next pattern |
| --- | --- |
| [Iterator](../Iterator/README.md) | [Command](../Command/README.md) |
