# CQRS

## Pattern Overview

A dispatcher records a shipment with its package count. The tracking screen needs a smaller view with just the order and destination.

**Category** [Application & Data](../README.md)

## Difficulty

🟡 **Intermediate**. Follow separate write and read contracts over shared data.

## Prerequisites

Be comfortable with records and constructor parameters that pass a shared store to two collaborators. Follow a command that writes shipment data and a query that returns a read model. Read Repository first for practice tracing reads and writes through a data boundary. [Repository](../Repository/README.md) · [Modern lesson order](../../../../../docs/LEARNING_GUIDE.md#modern-lesson-order)

## Intent

Give commands and queries independent responsibilities and data shapes.

## The Problem

A write validates shipping inputs, while a tracking read should expose only what the screen needs. A single shared API can tie unrelated validation and display needs together.

## Real-World Analogy

A ticket office records a departure with operational details. A public board shows the pieces a traveler needs to read.

## Without the Pattern

One shipment service can accept raw storage records and return them to callers. When the input and the tracking view change for different reasons, the same contract has to satisfy both.

## With the Pattern

ShipmentCommands validates a RecordShipment and writes to ShipmentStore. ShipmentQueries reads from the same store and maps the data to ShipmentSummary. This example uses one in-memory store with immediate visibility. Event sourcing and separate databases are independent architecture decisions.

```csharp
var store = new ShipmentStore();
var commands = new ShipmentCommands(store);
var recorded = commands.Record(new RecordShipment(101, "Budapest", 2));
var summary = new ShipmentQueries(store).Find(101);
```

## UML Class Diagram

```mermaid
classDiagram
    ShipmentCommands --> ShipmentStore : writes
    ShipmentCommands ..> RecordShipment : validates
    ShipmentStore o-- RecordShipment : holds
    ShipmentQueries --> ShipmentStore : reads
    ShipmentQueries ..> ShipmentSummary : projects
    CQRSExample ..> ShipmentCommands : dispatches
    CQRSExample ..> ShipmentQueries : reads
```

## File-by-File Explanation

| File | Responsibility |
| --- | --- |
| [CQRSExample.cs](CQRSExample.cs) | Queries before and after a command and prints the resulting read view. |
| [ShipmentCommands.cs](ShipmentCommands.cs) | Validates the required shipping input and submits a write. |
| [ShipmentQueries.cs](ShipmentQueries.cs) | Projects stored details to the tracking view without changing state. |
| [ShipmentStore.cs](ShipmentStore.cs) | Keeps the in-memory records and rejects duplicate shipment numbers. |
| [RecordShipment.cs](RecordShipment.cs) | Carries the input needed to record a shipment, including its package count. |
| [ShipmentSummary.cs](ShipmentSummary.cs) | Exposes only the identity and destination needed by the query result. |

## Step-by-Step Execution

Start with [CQRSExample.cs](CQRSExample.cs). Query order 101 before a shipment exists. Record the shipment with two packages. Query again to see the order number and destination, with the package count outside the read model.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run CQRS
```

## Expected Output

```text
Scenario: Recording and viewing a shipment
Before command: no shipment
Shipment recorded: True
Read view: order 101, destination Budapest
```

## Unit Tests Explained

The command changes what the query can see. Repeated reads preserve that result. A duplicate or invalid command leaves the existing state intact. [CQRSTests.cs](../../../../../tests/DesignPatterns.Tests/Application/CQRSTests.cs)

## When to Use

Split read and write responsibilities when their shapes or rules change independently.

## When Not to Use

Keep a short create-and-read workflow together while both operations genuinely use the same contract.

## Practical Exercise

Add a second query that returns package counts for warehouse staff. Leave the existing tracking summary and command unchanged.

## Related Patterns

[Repository](../Repository/README.md) decouples a feature from storage. [Command](../../Behavioral/Command/README.md) represents an action as an object.

[Back to Application & Data](../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Learning guide](../../../../../docs/LEARNING_GUIDE.md)
