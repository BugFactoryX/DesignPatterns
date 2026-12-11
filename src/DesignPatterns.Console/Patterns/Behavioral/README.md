# Behavioral patterns

These examples change how objects share operations, choices, and events. Begin with Strategy to trace one delegated call. Then work down the table toward designs with histories, state, and several collaborators.

| Lesson | What to follow | Open the runner |
| --- | --- | --- |
| [Strategy](Strategy/README.md) | Switch the calculation of payment fees while the checkout keeps the same API. | [StrategyExample.cs](Strategy/StrategyExample.cs) |
| [Iterator](Iterator/README.md) | Move through a playlist with independent cursors. | [IteratorExample.cs](Iterator/IteratorExample.cs) |
| [Template Method](TemplateMethod/README.md) | Follow document processing as subclasses customize one step of the workflow. | [TemplateMethodExample.cs](TemplateMethod/TemplateMethodExample.cs) |
| [Command](Command/README.md) | Represent edits as actions that the editor can run and undo. | [CommandExample.cs](Command/CommandExample.cs) |
| [Chain of Responsibility](ChainOfResponsibility/README.md) | Pass an expense request along until someone can decide. | [ChainOfResponsibilityExample.cs](ChainOfResponsibility/ChainOfResponsibilityExample.cs) |
| [Observer](Observer/README.md) | Subscribe price displays and follow the order of the updates they receive. | [ObserverExample.cs](Observer/ObserverExample.cs) |
| [Mediator](Mediator/README.md) | Route chat messages through a room that knows its participants. | [MediatorExample.cs](Mediator/MediatorExample.cs) |
| [State](State/README.md) | Follow an order as its state determines which operations it accepts. | [StateExample.cs](State/StateExample.cs) |
| [Memento](Memento/README.md) | Save an editor snapshot and restore both its text and cursor. | [MementoExample.cs](Memento/MementoExample.cs) |
| [Interpreter](Interpreter/README.md) | Evaluate an arithmetic expression by following the operations in its tree. | [InterpreterExample.cs](Interpreter/InterpreterExample.cs) |
| [Visitor](Visitor/README.md) | Apply price and fulfillment rules to physical and digital cart items. | [VisitorExample.cs](Visitor/VisitorExample.cs) |

[Pattern categories](../README.md) · [Behavioral fixtures](../../../../tests/DesignPatterns.Tests/Behavioral/README.md) · [Pattern comparisons](../../../../docs/PATTERN_COMPARISON.md)
