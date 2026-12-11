# Creational tests

These fixtures prove that objects are created, copied, or shared as the lessons describe. Start with Builder's earlier build and Prototype's independent copy. Both make it easy to see whether a later change leaked into an earlier object.

| Fixture | What it proves | Lesson |
| --- | --- | --- |
| [BuilderTests.cs](BuilderTests.cs) | Selected parts reach the finished computer and invalid memory is rejected. An earlier build keeps its original configuration. | [Builder](../../../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) |
| [PrototypeTests.cs](PrototypeTests.cs) | A new document starts with the same paragraphs and can be edited independently. | [Prototype](../../../src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md) |
| [FactoryMethodTests.cs](FactoryMethodTests.cs) | The subclass chooses delivery while the shared workflow validates the message. | [Factory Method](../../../src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) |
| [AbstractFactoryTests.cs](AbstractFactoryTests.cs) | The same screen can use different factories and each creates a matching family of controls. | [Abstract Factory](../../../src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) |
| [SingletonTests.cs](SingletonTests.cs) | Separate callers receive the same configuration, including during parallel access. | [Singleton](../../../src/DesignPatterns.Console/Patterns/Creational/Singleton/README.md) |

[Test project](../README.md) · [Run the tests](../../../docs/GETTING_STARTED.md#run-the-tests)
