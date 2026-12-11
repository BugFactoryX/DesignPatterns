# Creational Patterns

Creational patterns manage the way objects come into existence. They address construction with several steps, product selection, family compatibility, copying a configured object, and enforcing shared identity.

| Pattern | Difficulty | What the example demonstrates |
|---|---|---|
| [Abstract Factory](AbstractFactory/README.md) | Intermediate | Creates related products through a family-specific factory. |
| [Builder](Builder/README.md) | Beginner | Assembles a configurable computer through named construction steps. |
| [Factory Method](FactoryMethod/README.md) | Intermediate | Lets creator subclasses choose the product used by a shared workflow. |
| [Prototype](Prototype/README.md) | Beginner | Creates a new document by copying an existing document and its paragraphs. |
| [Singleton](Singleton/README.md) | Intermediate | Provides one lazily initialized, thread-safe application configuration. |

## How the patterns differ

Start with Builder for one configurable product. Pick Factory Method for a product an inherited workflow creates, or Abstract Factory for a compatible family. Prototype copies existing state. Singleton governs instance identity.

## Suggested learning order

Start with Builder and Prototype, then read Singleton. Study Factory Method before Abstract Factory to see how one product role grows into a family of roles.

Each folder owns its domain types and runner. The domain types have no dependencies on other patterns or the console. The runner implements the [common example contract](../../Common/IPatternExample.cs). Follow the [pattern template](../../../../docs/PATTERN_TEMPLATE.md) when extending a guide.

Continue with the [pattern comparisons](../../../../docs/PATTERN_COMPARISON.md) or go back to the [pattern library](../README.md).
