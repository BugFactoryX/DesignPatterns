# Structural tests

These fixtures verify what happens when objects are wrapped, shared, or composed. Read Facade first to see the before and after state of several devices, then try Adapter or Decorator to follow a call through a wrapper.

| Fixture | What it proves | Lesson |
| --- | --- | --- |
| [FacadeTests.cs](FacadeTests.cs) | Starting and ending a movie changes the right devices. An invalid title leaves the devices off. | [Facade](../../../src/DesignPatterns.Console/Patterns/Structural/Facade/README.md) |
| [AdapterTests.cs](AdapterTests.cs) | Whole-cent amounts reach the provider. Sub-cent amounts are rejected before the provider is called. | [Adapter](../../../src/DesignPatterns.Console/Patterns/Structural/Adapter/README.md) |
| [DecoratorTests.cs](DecoratorTests.cs) | Stacking options adds each label and its cost. | [Decorator](../../../src/DesignPatterns.Console/Patterns/Structural/Decorator/README.md) |
| [ProxyTests.cs](ProxyTests.cs) | The image is created on first display and reused on later displays. | [Proxy](../../../src/DesignPatterns.Console/Patterns/Structural/Proxy/README.md) |
| [CompositeTests.cs](CompositeTests.cs) | Nested sizes are summed, an empty directory counts as zero, and a directory owns its child list. | [Composite](../../../src/DesignPatterns.Console/Patterns/Structural/Composite/README.md) |
| [BridgeTests.cs](BridgeTests.cs) | Basic and advanced remotes work through the device contract with either device. | [Bridge](../../../src/DesignPatterns.Console/Patterns/Structural/Bridge/README.md) |
| [FlyweightTests.cs](FlyweightTests.cs) | Repeated species and color share one type object. A different color selects a different type. | [Flyweight](../../../src/DesignPatterns.Console/Patterns/Structural/Flyweight/README.md) |

[Test project](../README.md) · [Run the tests](../../../docs/GETTING_STARTED.md#run-the-tests)
