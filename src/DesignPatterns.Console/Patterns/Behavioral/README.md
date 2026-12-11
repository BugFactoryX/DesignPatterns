# Behavioral Patterns

Behavioral patterns organize the work done by objects and the messages between them. They address policy selection, lifecycle, multi-step workflows, request routing, history, notifications, and traversal.

| Pattern | Difficulty | What the example demonstrates |
|---|---|---|
| [Chain of Responsibility](ChainOfResponsibility/README.md) | Intermediate | Passes an approval request along linked handlers until one can decide. |
| [Command](Command/README.md) | Intermediate | Represents editor actions as objects that can be executed and undone. |
| [Interpreter](Interpreter/README.md) | Advanced | Evaluates arithmetic expressions by giving each syntax node its own rules. |
| [Iterator](Iterator/README.md) | Intermediate | Traverses a playlist through independent cursors that hide the underlying collection. |
| [Mediator](Mediator/README.md) | Intermediate | Routes messages through a chat room so participants can communicate without peer dependencies. |
| [Memento](Memento/README.md) | Advanced | Captures editor state as an opaque snapshot that can be restored later. |
| [Observer](Observer/README.md) | Intermediate | Notifies subscribed displays when a stock price changes. |
| [State](State/README.md) | Advanced | Delegates order operations to objects that encode the current lifecycle state. |
| [Strategy](Strategy/README.md) | Beginner | Selects interchangeable payment algorithms behind a common contract. |
| [Template Method](TemplateMethod/README.md) | Intermediate | Keeps document processing in a fixed order while subclasses supply a format-specific step. |
| [Visitor](Visitor/README.md) | Advanced | Adds cart calculations through double dispatch across distinct item types. |

## How the patterns differ

Strategy lets a caller select a policy. State applies the rules of the current lifecycle phase. Observer delivers subject updates to subscribers. Mediator chooses destinations based on peer interactions. Command records one request. Memento preserves state across edits.

## Suggested learning order

Start with Strategy and Template Method, then compare Strategy with State. Study Observer, Mediator, and Chain of Responsibility for communication. Pair Command with Memento for history, and finish with Iterator, Interpreter, and Visitor.

Each folder owns its domain types and runner. The domain types have no dependencies on other patterns or the console. The runner implements the [common example contract](../../Common/IPatternExample.cs). Follow the [pattern template](../../../../docs/PATTERN_TEMPLATE.md) when extending a guide.

Continue with the [pattern comparisons](../../../../docs/PATTERN_COMPARISON.md) or go back to the [pattern library](../README.md).
