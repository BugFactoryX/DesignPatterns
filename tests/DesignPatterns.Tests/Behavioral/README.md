# Behavioral tests

These fixtures check how objects collaborate. Start with a Strategy test that switches a fee calculation, then use an Observer or Command test to reason about the order of several actions.

| Fixture | What it proves | Lesson |
| --- | --- | --- |
| [StrategyTests.cs](StrategyTests.cs) | A switch changes the fee calculation while the context validates the amount and preserves the current strategy after a rejected replacement. | [Strategy](../../../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) |
| [IteratorTests.cs](IteratorTests.cs) | Cursors retain their own positions, follow the original order, and enforce their bounds. | [Iterator](../../../src/DesignPatterns.Console/Patterns/Behavioral/Iterator/README.md) |
| [TemplateMethodTests.cs](TemplateMethodTests.cs) | Shared validation and normalization happen before the subclass's format-specific work. | [Template Method](../../../src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md) |
| [CommandTests.cs](CommandTests.cs) | Edits undo in reverse order. Invalid text and failed undo preserve the history. | [Command](../../../src/DesignPatterns.Console/Patterns/Behavioral/Command/README.md) |
| [ChainOfResponsibilityTests.cs](ChainOfResponsibilityTests.cs) | The first eligible approver acts. The chain declines requests beyond every limit and rejects invalid amounts or handler configurations. | [Chain of Responsibility](../../../src/DesignPatterns.Console/Patterns/Behavioral/ChainOfResponsibility/README.md) |
| [ObserverTests.cs](ObserverTests.cs) | Subscriptions and nested updates preserve delivery order, including recovery after a receiver fails. | [Observer](../../../src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) |
| [MediatorTests.cs](MediatorTests.cs) | A message reaches the other members of the room and an outsider cannot send through it. | [Mediator](../../../src/DesignPatterns.Console/Patterns/Behavioral/Mediator/README.md) |
| [StateTests.cs](StateTests.cs) | Only actions allowed by the order's current state change it. | [State](../../../src/DesignPatterns.Console/Patterns/Behavioral/State/README.md) |
| [MementoTests.cs](MementoTests.cs) | A snapshot restores its editor's text and cursor. Ownership keeps snapshots bound to their editor. | [Memento](../../../src/DesignPatterns.Console/Patterns/Behavioral/Memento/README.md) |
| [InterpreterTests.cs](InterpreterTests.cs) | The expression tree determines grouping and reports arithmetic overflow. | [Interpreter](../../../src/DesignPatterns.Console/Patterns/Behavioral/Interpreter/README.md) |
| [VisitorTests.cs](VisitorTests.cs) | The item type selects the applicable price and fulfillment operation. | [Visitor](../../../src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md) |

[Test project](../README.md) · [Run the tests](../../../docs/GETTING_STARTED.md#run-the-tests)
