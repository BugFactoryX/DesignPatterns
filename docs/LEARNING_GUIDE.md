# Design patterns learning guide

Start here if you can read a little C# and have never used a design pattern. A pattern is a way to organize responsibilities when the same design problem shows up in different programs.

Follow the [learning path](../README.md#learning-path) in order. The pattern menu shows what the example teaches and the scenario it uses. Predict the output, run the example, and trace the calls from the runner into the source files. Then try the exercise and read the linked tests to see what behavior they check.

> [!TIP]
> Run [Builder](../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) first. You can learn each C# concept when it appears in a lesson.

## Classes and objects

A class defines the data and operations of a type. An object is one instance created from that definition. A constructor establishes its initial state, and a property exposes a value such as the amount of memory.

```csharp
var builder = new ComputerBuilder("Office CPU");
var computer = builder.WithMemory(16).Build();
Console.WriteLine(computer.MemoryGb);
```

The builder holds the choices while you configure the computer. The finished record holds the choices used for that build. [Builder lesson](../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md)

## Interfaces and polymorphism

An interface describes what a caller can ask an object to do. Polymorphism lets the caller use different implementations through that shared contract. In Strategy, the context asks whichever `IPaymentStrategy` it holds to calculate the simulated payment.

```csharp
var context = new PaymentContext(new CreditCardPayment());
var card = context.Pay(100m);
context.SetStrategy(new BankTransferPayment());
var transfer = context.Pay(100m);
```

The method call stays the same and the chosen object determines the fee. Visitor builds on this idea with overloads, or methods that share a name and take different parameter types. [Strategy](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) · [Visitor](../src/DesignPatterns.Console/Patterns/Behavioral/Visitor/README.md)

## Abstract classes and inheritance

A derived class inherits behavior from a base class. An abstract class can implement shared steps and require its subclasses to provide a missing step. In Factory Method, the base `NotificationSender.Send()` validates the request. The subclass supplies `CreateNotification()`.

```csharp
NotificationSender sender = new SmsSender();
var result = sender.Send("Your order is ready.");
```

Read Template Method next to see an entire processing sequence with a format-specific step. [Factory Method](../src/DesignPatterns.Console/Patterns/Creational/FactoryMethod/README.md) · [Template Method](../src/DesignPatterns.Console/Patterns/Behavioral/TemplateMethod/README.md)

## Composition and encapsulation

Composition builds behavior by giving one object another object to use. A Decorator holds a coffee and adds to its description and cost. Encapsulation keeps decisions about an object's data inside the object. `Document` owns its paragraph list and defines how to make an independent copy through `Clone()`.

```csharp
ICoffee coffee = new Syrup(new Milk(new Espresso()));
Console.WriteLine(coffee.Description);
```

Trace the call from `Syrup` through `Milk` to `Espresso` and back. [Decorator](../src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) · [Prototype](../src/DesignPatterns.Console/Patterns/Creational/Prototype/README.md)

## Dependency injection

Injecting a dependency means supplying an object a class needs, usually when constructing that class. In Bridge, the runner decides which device the remote controls. `RemoteControl` uses that device through `IDevice`.

```csharp
IDevice television = new Television();
var remote = new RemoteControl(television);
remote.TogglePower();
```

The caller can also supply a radio. Both devices follow the same contract. [Bridge](../src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md)

## SOLID in practice

| Principle | Question to ask | Example in this repository |
|---|---|---|
| Single responsibility | What kind of change should lead me to this class? | [Strategy](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) separates shared payment validation from individual fee formulas. |
| Open/closed | Can a new case use the existing contract? | A new `IPaymentStrategy` can work with the same `PaymentContext.Pay()` entry point. |
| Liskov substitution | Does each implementation honor what the caller expects? | [Proxy](../src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md) lets a caller use either an `ImageProxy` or a `BitmapImage` through `IImage.Display()`. |
| Interface segregation | Which operations does this caller actually need? | `IImage` exposes the single operation a display caller needs. [Image contract](../src/DesignPatterns.Console/Patterns/Structural/Proxy/IImage.cs) |
| Dependency inversion | Can a high-level operation depend on a contract? | [Bridge](../src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) lets a remote depend on `IDevice`, which a television or radio can implement. |

## Coupling and cohesion

Coupling describes how many details one part must know about another. An Adapter confines details of the legacy payment API to one place. Cohesion describes how closely a component's responsibilities belong together. The Facade groups the steps for starting and ending a movie session while its devices continue to manage their own state. [Adapter](../src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) · [Facade](../src/DesignPatterns.Console/Patterns/Structural/Facade/README.md)

## Design patterns and architectural patterns

Design patterns describe a collaboration among objects, such as a context delegating to a payment strategy. Architectural patterns shape larger parts of a system, including how components communicate and where responsibilities live. Here, the architecture separates the catalog, console presentation, and pattern examples inside one executable project. [Project architecture](ARCHITECTURE.md)

## Choosing a pattern

| If the code needs to… | Explore |
|---|---|
| Configure one object through readable steps | [Builder](../src/DesignPatterns.Console/Patterns/Creational/Builder/README.md) |
| Build a compatible family of objects | [Abstract Factory](../src/DesignPatterns.Console/Patterns/Creational/AbstractFactory/README.md) |
| Connect a caller to a mismatched interface | [Adapter](../src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) |
| Choose one of several exchangeable algorithms | [Strategy](../src/DesignPatterns.Console/Patterns/Behavioral/Strategy/README.md) |
| Let multiple consumers react to a change | [Observer](../src/DesignPatterns.Console/Patterns/Behavioral/Observer/README.md) |

## Keeping the design small

Start with the direct C# version. Identify a specific change that makes it hard to maintain, such as adding a second pricing method or keeping a history of edits. Add the roles that solve that problem and keep the result observable. A direct call or a short conditional often works well when the operation stays small and fixed.

> [!NOTE]
> Similar-looking patterns can solve different problems. An Adapter changes the contract a caller sees, while a Proxy keeps it and controls access. Use [the comparison guide](PATTERN_COMPARISON.md) to work through more decisions like this.

[Repository home](../README.md) · [Learning path](../README.md#learning-path) · [Pattern index](PATTERN_INDEX.md) · [Documentation](README.md)
