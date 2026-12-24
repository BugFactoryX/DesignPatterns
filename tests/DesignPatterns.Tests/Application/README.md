# Application & Data tests

Follow an operation from its input to the observable state it changes. The fixtures use local data and isolate the defining behavior of each pattern.

| Fixture | What it verifies |
| --- | --- |
| [SimpleFactoryTests.cs](SimpleFactoryTests.cs) | Both formats are selected correctly and an unknown format is rejected. |
| [ResultTests.cs](ResultTests.cs) | Accepted orders update stock and rejected ones explain why while preserving stock. |
| [RepositoryTests.cs](RepositoryTests.cs) | Stored identities can be read and updated, and missing orders leave others alone. |
| [UnitOfWorkTests.cs](UnitOfWorkTests.cs) | A batch commits together, rollback clears staged work, and a failed commit leaves the store intact. |
| [SpecificationTests.cs](SpecificationTests.cs) | Payment and region conditions can be reused and combined to select orders. Missing predicates, regions, and operands are rejected before evaluation. |
| [CQRSTests.cs](CQRSTests.cs) | Commands and queries expose separate contracts, and rejected writes preserve the read state. |
| [CacheAsideTests.cs](CacheAsideTests.cs) | Reads use the cache when present, successful writes invalidate it, and failed writes preserve valid data. |

[Test project](../README.md) · [Application & Data lessons](../../../src/DesignPatterns.Console/Patterns/Application/README.md)
