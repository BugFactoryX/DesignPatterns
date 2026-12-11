# Application & Data patterns

These examples organize how an application creates objects, reports outcomes, and works with data. Each runner uses local data. Start with Simple Factory and Result to learn the smallest boundaries, then follow read and write responsibilities through the rest of the table.

| Lesson | Follow the runner |
| --- | --- |
| [Simple Factory](SimpleFactory/README.md) | [Select a receipt formatter](SimpleFactory/SimpleFactoryExample.cs). |
| [Result](Result/README.md) | [Place an order and inspect its outcome](Result/ResultExample.cs). |
| [Repository](Repository/README.md) | [Find an order and save its dispatch state](Repository/RepositoryExample.cs). |
| [Unit of Work](UnitOfWork/README.md) | [Commit an order and its stock change together](UnitOfWork/UnitOfWorkExample.cs). |
| [Specification](Specification/README.md) | [Combine payment and region rules](Specification/SpecificationExample.cs). |
| [CQRS](CQRS/README.md) | [Write a shipment and query a smaller read view](CQRS/CQRSExample.cs). |
| [Cache-Aside](CacheAside/README.md) | [Read a price and reload it after invalidating the cache](CacheAside/CacheAsideExample.cs). |

[Back to categories](../README.md) · [Application tests](../../../../tests/DesignPatterns.Tests/Application/README.md)
